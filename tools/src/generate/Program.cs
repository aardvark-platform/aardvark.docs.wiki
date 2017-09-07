using Octokit;
using Semver;
using System;
using System.Linq;

namespace generate
{
    class Program
    {
        static void Main(string[] args)
        {
            var client = new GitHubClient(new ProductHeaderValue("aardvark.docs-generate"));
            var tags = client.Repository
                .GetAllTags("aardvark-platform", "aardvark.base").Result
                .Select(x => SemVersion.Parse(x.Name))
                ;
            Console.WriteLine($"min: {tags.Min()}");
            Console.WriteLine($"max: {tags.Max()}");
        }
    }
}
