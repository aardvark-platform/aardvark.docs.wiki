The former [example](https://github.com/aardvark-platform/aardvark.rendering/blob/master/src/Demo/Examples/LiveDemo.fsx) moved in a more concise manner to [walkthrough](https://github.com/aardvark-platform/walkthrough/blob/master/src/InteractiveNet471/LiveDemo.fsx) , see [issue](https://github.com/aardvark-platform/aardvark.rendering/issues/36).

In order to use rendering in interactive environments you need:
 - 64bit f# interactive
 - on linux you might want to install devil and assimp (as normal)
 - on windows those dependencies are automatically loaded via a hacky [script](https://github.com/aardvark-platform/aardvark.rendering/blob/master/src/Application/Aardvark.Application.Utilities/FsiHelper.fsx). In walkthrough we used paket to reference this file [directly](https://github.com/aardvark-platform/walkthrough/blob/master/paket.dependencies#L31). Either copy and modify it or better do the same.
 - generate paket [load scripts](https://fsprojects.github.io/Paket/paket-generate-load-scripts.html). In walkthrough i checked them in.
 - then you are ready to [go](https://github.com/aardvark-platform/walkthrough/blob/master/src/InteractiveNet471/LiveDemo.fsx) as described here.

Potential problems:
 - assembly/dependency loading in sandbox environments is a little bit tricky. In `FsiHelper.InteractiveHelper.init()` we assume that aardvark.scenegraph, aardvark.scenegraph.io are available and can be loaded in order to unpack their native dependencies.
 - currently the fsi setup is only usable in net471 and winforms windows due to [issue](https://github.com/aardvark-platform/aardvark.rendering/issues/37)

Hope all rocks now for your interactive experience :)