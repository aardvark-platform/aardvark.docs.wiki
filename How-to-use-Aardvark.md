# Outline

The aardvark platform consists of ~12 core and community repositories hosting more than 70 packages. Thus, the term "using aardvark" reaches from using aardvark utilities up to using the full power of the platform for commercial and industry projects benefiting from experience, research results and libraries originated from the community and ecosystem. 
Next, we give severeal answers on how to use aardvark...

## How to contribute

Additionally to standard fork/pull request system, we provide discussion platforms on [gitter](https://gitter.im/aardvark-platform/Lobby).

## Using aardvark utilities, algorithms and data-structures

[nuget](https://www.nuget.org/packages?q=aardvark) currently lists ~70 aardvark packages. You can simple use them with [nuget](https://www.nuget.org) directly or [paket](https://fsprojects.github.io/Paket/).
All packages are published in [netstandard 2.0](https://docs.microsoft.com/en-us/dotnet/standard/net-standard) which means they can be used from C#/F# or any other language running in the dotnetcore/netframework.
The environment and all base packages are open source (Apache 2.0 licenced) and platform independent. Aardvark.Base is just like any other nuget package, all standard. docs on how to use f# with vscode for example can be found [here].(https://docs.microsoft.com/en-us/dotnet/fsharp/get-started/get-started-vscode).

The [aardvark.base repository](https://github.com/aardvark-platform/aardvark.base) includes packages for:
 - Aardvark.Base Math, Math data types such as vectors, matrices, transformations and much much more....

   ![math stuff](images/math.png)
 - Aardvark.Base.FSharp: Algorithms and datastructures, Persistent data structures, Attribute Grammar Implementation, Native Interop helpers, AMD64 assembler,....

   ![sharp stuff](images/fsharp.png)


## Using aardvark's incremental system

Although also the incremental system can be used using C# [see here](https://github.com/aardvark-platform/walkthrough/blob/master/src/IncrementalSystem-CSharp/Program.cs), we recommend using F# at least for modules focusing on incremental evaluation and rendering.

In the [aardvark.base repository](https://github.com/aardvark-platform/aardvark.base), two packages are concerned with incremental computation:
 - Aardvark.Base.Incremental: our incremental system which is the main driver for our high-performance rendering engine..... 

    ![mod system usage](images/mod.png)
 - Aardvark.Base.Runtime interesting tools such for code generation/JIT etc


## Using aardvark for graphics or general purpose GPU programming

Clearly, for graphics we need proper graphics drivers. On linux, we additionally require runtime libraries, for development typically installed using the disto's package manager, see [here](https://github.com/aardvark-platform/aardvark.docs/wiki/Linux-Support).

Relevant packages are Aardvark.Rendering.* in the [aardvark.rendering repository](https://github.com/aardvark-platform/aardvark.rendering), a simple demo application can be found [here](https://github.com/aardvark-platform/walkthrough/blob/master/src/PlainAardvarkRendering-NetCore/Program.fs).
Either you reference all packages as you prefer (using nuget or paket) or alternatively you can also use our [template](https://github.com/aardvark-platform/template) project to create a fresh project with all references already added to the project.

All related packages are licensed under Apache 2.0.

  - Easy to use scene setup and windowing framework
    
    ![window](images/window.png)

  - High performance rendering for 3D scenes

    ![perf](images/perf.png)

  - [FShade](http://fshade.org) powered composable shaders and GPUGPU

    ![gpgpu](images/gpgpu.png)

## Using aardvark for combining modern purely functional graphics and UI with high performance rendering

[Aardvark.Media](https://github.com/aardvark-platform/aardvark.media), Apache 2.0 licensed provides a purely functional ELM-style frontend for aardvark applications.
The purely functional approach greatly improves flexibility and rapid development capabilities for applications with user interaction.
The unique point of aardvark.media is the combination of high-level purely functional API and high-performance rendering capabilities of aardvark.rendering.

  - Use aardvark rendering engine in web browsers

    ![media](images/media2.png)

  - mix 3D content with browser content 
   
    ![3dchrome](images/cef3d2.png)

## Using Aardvark for innovation in graphics related applications in commercial settings

There are a couple of  libraries in the platform, e.g. out-of-core data-structures, photogrammetry or tools for processing volume data all licenced under AFERO dual licence. [todo stefan]

contact: ask@aardvark.graphics

## Using Aardvark libraries in research and academia

Since large parts of the libraries are Apache 2.0 the interesting parts are repositories under dual licensing sheme. Here we provide special licensing options/agreements.

contact: ask@aardvark.graphics

## Using Aardvark for novel application fields, research projects or commercial projects whenever customization is needed.

![segmentation](images/segmentation2.png)

contact: ask@aardvark.graphics