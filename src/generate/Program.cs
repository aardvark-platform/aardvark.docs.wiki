using Octokit;
using Semver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;

namespace generate
{
    class Program
    {
        static (string owner, string repo)[] Config = new[]
            {
                (owner: "aardvark-platform", repo: "aardvark.base"),
                (owner: "aardvark-platform", repo: "aardvark.media"),
                (owner: "aardvark-platform", repo: "aardvark.rendering"),
                (owner: "aardvark-platform", repo: "aardvark.algodat"),
                (owner: "krauthaufen", repo: "fshade"),
            };

        static void Main(string[] args)
        {
            //var template = File.ReadAllText("Status.md.template");

            //var client = new GitHubClient(new ProductHeaderValue("aardvark.docs-generate"))
            //{
            //    Credentials = new Credentials("b_575c5c64600a8d9717de79e31d1edbf7cafa36c")
            //};

            //var s = GeneratePakete(client);
            //template = template.Replace("$PAKETE", s);

            //File.WriteAllText("Status.md", template);
        }

        static string NugetBadge(string package)
        {
            return $"[![NuGet version](https://img.shields.io/nuget/v/{package}.svg)](https://www.nuget.org/packages/{package})";
        }
        static string LicenseBadge(string owner, string repo)
        {
            return $"[![license](https://img.shields.io/github/license/{owner}/{repo}.svg)](https://github.com/{owner}/{repo}/blob/master/LICENSE)";
        }

        static string GeneratePakete(GitHubClient client)
        {
            var result = "";
            foreach (var c in Config)
            {
                var latestTag = GetLatestTag(client, c.owner, c.repo);
                var nugets = GetNugetPaketIds(client, c.owner, c.repo);
                var license = LicenseBadge(c.owner, c.repo);

                var first = $"[{c.repo}](https://github.com/{c.owner}/{c.repo}) | `{nugets.First()}` | {NugetBadge(nugets.First())} | {license}\n";
                result += first;
                Console.WriteLine(first);
                foreach (var x in nugets.Skip(1))
                {
                    var line = $"| | `{x}` | {NugetBadge(x)}\n";
                    result += line;
                    Console.WriteLine(line);
                }
            }

            return result;
        }

        /*
        [aardvark.base](https://github.com/aardvark-platform/aardvark.base) | [Aardvark.Base](https://www.nuget.org/packages/Aardvark.Base/) | [$AARDVARK.BASE.VERSION.LATEST](https://github.com/aardvark-platform/aardvark.base/releases)
        $AARDVARK.BASE.PAKETE
        */

        static string[] GetNugetPaketIds(GitHubClient client, string owner, string repo)
        {
            //Console.WriteLine($"GetNugetPaketIds(\"{repo}\")");
            var wc = new WebClient();
            var content = client.Repository.Content;
            var result = GetAllContentsRecursive(client.Repository.Content, owner, repo, "src")
                .Where(x => x.Name.ToLowerInvariant() == "paket.template")
                .OrderBy(x => x.Name)
                .Select(x => GetPaketTemplateEntry(wc.DownloadString(x.DownloadUrl), "id"))
                .ToArray()
                ;
            //foreach (var x in result) Console.WriteLine($"    {x}");
            //Console.WriteLine("    .");
            return result;
        }

        static IEnumerable<RepositoryContent> GetAllContentsRecursive(IRepositoryContentsClient content, string owner, string repo, string path)
        {
            var xs = content.GetAllContents(owner, repo, path).Result;
            foreach (var x in xs)
            {
                yield return x;

                if (x.Type.Value == ContentType.Dir)
                {
                    var ys = GetAllContentsRecursive(content, owner, repo, x.Path);
                    foreach (var y in ys)
                    {
                        yield return y;
                    }
                }
            }
        }

        static string GetPaketTemplateEntry(string template, string key)
        {
            key = key.ToLowerInvariant();
            return template
                .Split('\n')
                .Select(line => line.Split(' ').ToArray())
                .SingleOrDefault(lineTokens => lineTokens[0].ToLowerInvariant() == key)
                ?[1]
                ;
        }

        static string GetLatestTag(GitHubClient client, string owner, string repo)
        {
            var allTags = client
                .Repository
                .GetAllTags(owner, repo)
                .Result
                ;

            return allTags
                .Select(x => SemVersion.TryParse(x.Name, out SemVersion v) ? v : null)
                .Where(x => x != null)
                .Max()
                .ToString()
                ;
        }
    }
}
