![alt text](images/aard.png "Logo Title Text 1")

[The community website](https://aardvarkians.com) | [Gallery](Gallery) | [Status](Status) | [Blog](http://blog.aardvark.graphics) | [Ask](http://ask.aardvark.graphics)

**Aardvark is an open-source platform for visual computing, real-time graphics and visualization.**

As a research platform, Aardvark has a very strong emphasis on advancing the state-of-the-art in visual computing systems. Some unique features include
* a fully [incremental rendering](https://github.com/aardvarkplatform/aardvark.docs/wiki/Incremental-Rendering) VM,
* semantic composition of language-integrated shaders, and
* elm-style application development.

Based on a functional-first programming paradigm, Aardvark is one of the most efficient platforms in terms of raw rendering performance, throughput, resource consumption, and rapid prototyping of complex visual computing applications.

Aardvark is also used in industrial-scale real-world systems. It routinely handles terabytes of data, integrates sophisticated computer vision, graphics, and data management algorithms, and drives complex workflows and user interfaces.

## Install - Open Source Development Environment
* [Minimal development setup: dotnet sdk & f#](https://fsharp.org/)
* [Notes on VS Code](Visual-Studio-Code)
* [Notes on VisualStudio](Visual-Studio)
* [Supported Platforms](Supported-Platforms)
* [Notes on Linux Support](Linux-Support)

## Quickstart
* [Hello World](Hello-World-Tutorial)
* [Setup a new project](https://www.youtube.com/watch?v=uFtN9J52-nw)
* [Add project to existing Solution](Add-new-project-to-existing-Solution)


## Tooling
* [Common Problems](Common-Problems)
* [The build system](Build-System)
* [The runtime system](Runtime-System)
* [Running rendering in interactive shell](interactive-rendering)


## Demos & Examples
* [Examples](Examples)
* [Speed Coding](https://www.youtube.com/watch?v=QjVRJworUOw)

## Showcases
* [Photogrammetry library & tooling](https://www.youtube.com/watch?v=8POjKsNhEdQ)

## Window Systems and other real world concerns
* [dotnet core, net framework etc](windowSystems)

## Debugging Techniques & How to Contribute
* [General Debugging Development Techniques (TODO)](patches)
* [OpenGL Backend - Debugging](GLDebugging)

## FAQ Aardvark Programming
* [Aardvark vs Mainloop vs Animation (TODO)](animation)
* [Traceable data types in the incremental system](traceable)
* [Push Pull vs the incremental system (TODO)](pushPull)

## FShade
* [Overview (in Progress)](FShadeOverview)
* [The FShade EffectDebugger](FShade-EffectDebugger)

## Tutorials
* [Aardvark.Media](Aardvark.Media)
  * [Learning Aardvark.Media #1](Learning-Aardvark.Media-%231)
  * [Learning Aardvark.Media #2](Learning-Aardvark.Media-%232)
  * [Learning Aardvark.Media #3](Learning-Aardvark.Media-%233)
  * [Animations](Aardvark.Media-Animations)
  * [Aardvark.Media Demos](Aardvark.Media.Demos)
* [Adaptive World](Adaptive-World-Tutorial)
* [Gravity](Gravity-Tutorial)
* [Example Code and Demos - (old rendering-examples)](https://github.com/vrvis/aardvark.rendering/tree/master/src/Demo/Examples)
* [The Almighty Mod System](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/base/adaptive-functional-programming.html)
* [Publish dotnet project to .exe](Publishing-dotnet-project-to-self-contained-.exe-file)

## Cool university and community projects
* [Philipp Erler's thesis on Haptic Feedback in Room Scale VR](https://philipperler.net/2017/06/13/haptic-feedback-in-room-scale-vr/) and [here](https://github.com/ErlerPhilipp/VR_DA). Notably, this is based on ELM style app with physics and vr integration
* [Samy the salmon by Martin Mautner and Lisa Kellner](https://github.com/gnufu/SamyTheSalmon) shows realtime rendering in effects in aardvark.rendering

## Gotchas
* [Windows/git/ssh configuration](ssh)

## Cheatsheets
* [Vectors and Matrices](Vectors-and-Matrices)
* [Transformations](Transformations)
* [Images](Images)
* [Colors and Color Spaces](Colors-and-Color-Spaces)
* [Geometry](Geometry)
* [Point Clouds](Point-Clouds)
* [Incremental Computation](Incremental-Computation)
* [Scene Graph](Scene-Graph)
* [Shaders](Shaders)
* [Applications](Applications)
* [F# Tips & Tricks](F%23-Tips-&-Tricks)
* [Logging](Logging)

## API Documentation
* [Automatically Generated Documentation](https://rawgit.com/vrvis/aardvark.base/docs/docs/api/Aardvark.Base/index.html)
* [Aardvark 5.0 changelog](Aardvark-5.0-changelog)
* [Aardvark 5.1 changelog](Aardvark-5.1-changelog)
* [Aardvark 5.2 changelog](Aardvark-5.2-changelog)
* [Aardvark Rendering 5.3 changelog](Aardvark-Rendering-5.3-changelog)

## Aardvark.Media
* [Aardvark.Media API](Aardvark.Media-API)
* [Custom Events for communicating between DomNodes](Custom-Events)
* [Obtaining ClientValues (viewTrafo, projTrafo, etc.)](client-values)
* [Deploying embedded resources](Deployment-of-WebResources)

## Resources
* [Incremental Rendering?](Incremental-Rendering)
* [Dependency Injection via 'Lens Configs'](Dependency-Injection-with-Lense-Configs)
* [Discriminated Unions in FShade](Discriminated-Unions-in-FShade)
* [Vertex Indexing in FShade Geometry shader](Vertex-Indexing-in-FShade-Geometry-shader)
* [Using FsPickler](Using-FsPickler)
* [Elmish](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/Elmish.html)
* [Functional Language Fundamentals](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/base/functional-language-fundamentals.html)
* [Functional Data Structure Concepts](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/base/fundamental-data-structure-concepts.html)
* [Functional Programming & F# Speak](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/base/concepts-and-names.html)
* [Compilation Scheme - Aardvark.Compiler.DomainTypes](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/DomainTypeGeneration.html)
* [PixImage usage](PixImage-usage)
* [Embedded Browser](Embedded-Browser)
* [type constraints and inline calls in F#](http://theburningmonk.com/2011/12/f-inline-functions-and-member-constraints/)
* [Handling Keyboard Inputs with Active Patterns](Handling-Keyboard-Inputs-with-Active-Patterns)

## Publications

Many of Aardvark's core concepts have been peer-reviewed by experts in their fields and published at major scientific conferences.

[[1]] Georg Haaser, Harald Steinlechner, Stefan Maierhofer, and Robert F. Tobler. 2015. **An incremental rendering VM**. In Proceedings of the 7th Conference on High-Performance Graphics (HPG '15), Stephen Spencer (Ed.). ACM, New York, NY, USA, 51-60.

[[2]] Georg Haaser, Harald Steinlechner, Michael May, Michael Schwärzler, Stefan Maierhofer, Robert F. Tobler. 2015. **Semantic Composition of Language-Integrated Shaders**. In Computer Vision, Imaging and Computer Graphics - Theory and Applications: International Joint Conference, VISIGRAPP 2014, Lisbon, Portugal, January 5-8, 2014, Revised Selected Papers. Springer International Publishing, ISBN 978-3-319-25117-2, pp. 45-61.

[[3]] Georg Haaser, Harald Steinlechner, Michael May, Michael Schwärzler, Stefan Maierhofer and Robert F. Tobler, "**CoSMo: Intent-based composition of shader modules**," 2014 International Conference on Computer Graphics Theory and Applications (GRAPP), Lisbon, Portugal, 2014, pp. 1-11.

[[4]] Michael Wörister, Harald Steinlechner, Stefan Maierhofer, and Robert F. Tobler. 2013. **Lazy incremental computation for efficient scene graph rendering**. In Proceedings of the 5th High-Performance Graphics Conference (HPG '13). ACM, New York, NY, USA, 53-62.

[1]: https://www.researchgate.net/publication/281104016_An_Incremental_Rendering_VM
[2]: https://www.researchgate.net/publication/259964757_CoSMo_Intent-based_Composition_of_Shader_Modules
[3]: https://www.researchgate.net/publication/259964757_CoSMo_Intent-based_Composition_of_Shader_Modules
[4]: https://www.researchgate.net/publication/262320316_Lazy_incremental_computation_for_efficient_scene_graph_rendering
