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
                (owner: "krauthaufen", repo: "fshade"),
            };

        static void Main(string[] args)
        {
            var template = File.ReadAllText("Status.md.template");
            
            var client = new GitHubClient(new ProductHeaderValue("aardvark.docs-generate"))
            {
                Credentials = new Credentials("b_575c5c64600a8d9717de79e31d1edbf7cafa36c")
            };

            var s = GeneratePakete(client);
            template = template.Replace("$PAKETE", s);

            //var AARDVARK_BASE_VERSION_LATEST = GetLatestTag(client, "aardvark.base");
            //var AARDVARK_RENDERING_VERSION_LATEST = GetLatestTag(client, "aardvark.rendering");
            //var AARDVARK_MEDIA_VERSION_LATEST = GetLatestTag(client, "aardvark.media");
            //Console.WriteLine($"max: {AARDVARK_BASE_VERSION_LATEST}");
            //Console.WriteLine($"max: {AARDVARK_RENDERING_VERSION_LATEST}");
            //Console.WriteLine($"max: {AARDVARK_MEDIA_VERSION_LATEST}");
            //template = template.Replace("$AARDVARK.BASE.VERSION.LATEST", AARDVARK_BASE_VERSION_LATEST);
            //template = template.Replace("$AARDVARK.RENDERING.VERSION.LATEST", AARDVARK_RENDERING_VERSION_LATEST);
            //template = template.Replace("$AARDVARK.MEDIA.VERSION.LATEST", AARDVARK_MEDIA_VERSION_LATEST);

            //var AARDVARK_BASE_PAKETE = string.Join('\n', GetNugetPaketIds(client, "aardvark-platform", "aardvark.base").Select(x => $" | | [{x}](https://www.nuget.org/packages/{x})"));
            //var AARDVARK_RENDERING_PAKETE = string.Join('\n', GetNugetPaketIds(client, "aardvark-platform", "aardvark.rendering").Select(x => $" | | [{x}](https://www.nuget.org/packages/{x})"));
            //var AARDVARK_MEDIA_PAKETE = string.Join('\n', GetNugetPaketIds(client, "aardvark-platform", "aardvark.media").Select(x => $" | | [{x}](https://www.nuget.org/packages/{x})"));
            //var FSHADE_PAKETE = string.Join('\n', GetNugetPaketIds(client, "krauthaufen", "fshade").Select(x => $" | | [{x}](https://www.nuget.org/packages/{x})"));
            //template = template.Replace("$AARDVARK.BASE.PAKETE", AARDVARK_BASE_PAKETE);
            //template = template.Replace("$AARDVARK.RENDERING.PAKETE", AARDVARK_RENDERING_PAKETE);
            //template = template.Replace("$AARDVARK.MEDIA.PAKETE", AARDVARK_MEDIA_PAKETE);

            File.WriteAllText("Status.md", template);
        }

        private static string NugetBadge(string package)
        {
            return $"[![NuGet version](https://img.shields.io/nuget/v/{package}.svg)](https://www.nuget.org/packages/{package})";
        }
        private static string LicenseBadge(string owner, string repo)
        {
            return $"[![license](https://img.shields.io/github/license/{owner}/{repo}.svg)](https://github.com/{owner}/{repo}/blob/master/LICENSE)";
        }

        private static string GeneratePakete(GitHubClient client)
        {
            var result = "";
            foreach (var c in Config)
            {
                var latestTag = GetLatestTag(client, c.owner, c.repo);
                var nugets = GetNugetPaketIds(client, c.owner, c.repo);
                var license = LicenseBadge(c.owner, c.repo);

                var first = $"[{c.repo}](https://github.com/{c.owner}/{c.repo}) | {nugets.First()} | {NugetBadge(nugets.First())} | {license}\n";
                result += first;
                Console.WriteLine(first);
                foreach (var x in nugets.Skip(1))
                {
                    var line = $"| | {x} | {NugetBadge(x)}\n";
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

        private static string[] GetNugetPaketIds(GitHubClient client, string owner, string repo)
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

        private static IEnumerable<RepositoryContent> GetAllContentsRecursive(IRepositoryContentsClient content, string owner, string repo, string path)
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

        private static string GetPaketTemplateEntry(string template, string key)
        {
            key = key.ToLowerInvariant();
            return template
                .Split('\n')
                .Select(line => line.Split(' ').ToArray())
                .SingleOrDefault(lineTokens => lineTokens[0].ToLowerInvariant() == key)
                ?[1]
                ;
        }

        private static string GetLatestTag(GitHubClient client, string owner, string repo)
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
