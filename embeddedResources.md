The portable mechanism for deploying *.js/*.css/ files in aardvark.media is to use assembly resources.
In your WebPart, add an entry point using ``Reflection.assemblyWebPart :: System.Type -> WebPart`` as demonstrated here:
[AssembleWebPart](https://github.com/aardvark-platform/aardvark.media/blob/master/src/Examples%20(dotnetcore)/03%20-%20D3Integration/Program.fs#L25)

For libraries, we propose to follow the pattern to define a marker type `EmbeddedResources`. Users of the library manually need to register all assembly web parts using the EmbeddedResources type provided by the namespace of the library.
[Dummy Type](https://github.com/aardvark-platform/aardvark.media/blob/master/src/Aardvark.UI.Primitives/UI.Primitives.Simple.fs#L6)