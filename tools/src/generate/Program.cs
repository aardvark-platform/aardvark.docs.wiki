using Octokit;
using Semver;
using System;
using System.IO;
using System.Linq;
using System.Net;

namespace generate
{
    class Program
    {
        static void Main(string[] args)
        {
            var template = File.ReadAllText("Status.md.template");


            var client = new GitHubClient(new ProductHeaderValue("aardvark.docs-generate"))
            {
                Credentials = new Credentials("3_513f7cd91e0294769651f74ace7bc77c1dd065f")
            };

            var AARDVARK_BASE_VERSION_LATEST = GetLatestTag(client, "aardvark.base");
            var AARDVARK_RENDERING_VERSION_LATEST = GetLatestTag(client, "aardvark.rendering");
            var AARDVARK_MEDIA_VERSION_LATEST = GetLatestTag(client, "aardvark.media");
            Console.WriteLine($"max: {AARDVARK_BASE_VERSION_LATEST}");
            Console.WriteLine($"max: {AARDVARK_RENDERING_VERSION_LATEST}");
            Console.WriteLine($"max: {AARDVARK_MEDIA_VERSION_LATEST}");
            template = template.Replace("$AARDVARK.BASE.VERSION.LATEST", AARDVARK_BASE_VERSION_LATEST);
            template = template.Replace("$AARDVARK.RENDERING.VERSION.LATEST", AARDVARK_RENDERING_VERSION_LATEST);
            template = template.Replace("$AARDVARK.MEDIA.VERSION.LATEST", AARDVARK_MEDIA_VERSION_LATEST);

            var AARDVARK_BASE_PAKETE = string.Join('\n', GetPakete(client, "aardvark.base").Select(x => $" | | [{x}](https://www.nuget.org/packages/{x})"));
            var AARDVARK_RENDERING_PAKETE = string.Join('\n', GetPakete(client, "aardvark.rendering").Select(x => $" | | [{x}](https://www.nuget.org/packages/{x})"));
            var AARDVARK_MEDIA_PAKETE = string.Join('\n', GetPakete(client, "aardvark.media").Select(x => $" | | [{x}](https://www.nuget.org/packages/{x})"));
            template = template.Replace("$AARDVARK.BASE.PAKETE", AARDVARK_BASE_PAKETE);
            template = template.Replace("$AARDVARK.RENDERING.PAKETE", AARDVARK_RENDERING_PAKETE);
            template = template.Replace("$AARDVARK.MEDIA.PAKETE", AARDVARK_MEDIA_PAKETE);

            File.WriteAllText("Status.md", template);
        }

        private static string[] GetPakete(GitHubClient client, string repo)
        {
            var wc = new WebClient();
            var content = client.Repository.Content;
            return
                content.GetAllContents("aardvark-platform", repo, "src").Result
                .Where(x => x.Type.Value == ContentType.Dir)
                .Select(x =>
                    content.GetAllContents("aardvark-platform", repo, x.Path).Result
                    .SingleOrDefault(y => y.Name.ToLowerInvariant() == "paket.template")
                    )
                .Where(x => x != null)
                .Select(x => GetPaketTemplateEntry(wc.DownloadString(x.DownloadUrl), "id"))
                .OrderBy(x => x)
                .ToArray()
                ;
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

        private static string GetLatestTag(GitHubClient client, string repo)
        {
            return client
                .Repository
                .GetAllTags("aardvark-platform", repo).Result
                .Select(x => SemVersion.TryParse(x.Name, out SemVersion v) ? v : null)
                .Where(x => x != null)
                .Max()
                .ToString()
                ;
        }
    }
}
