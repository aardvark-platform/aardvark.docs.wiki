The OpenGL driver may produce errors. These are difficult to debug.

![](https://raw.githubusercontent.com/aardvark-platform/aardvark.docs/master/data/wiki/errors.png)

Aardvark.Rendering lets you inspect the call that produces such an error. To enable this:

* Set Config.CheckErrors to true

![](https://raw.githubusercontent.com/aardvark-platform/aardvark.docs/master/data/wiki/checkerrors.png)

* Create your application with debug mode enabled by calling the constructor with true as argument

![](https://raw.githubusercontent.com/aardvark-platform/aardvark.docs/master/data/wiki/app.png)

* In the Aardvark.Rendering code (addsource it if needed!) go to the file `Aardvark.Rendering.GL/Core/Config.fs` and find the function called `Error.debug` (around line 90). Breakpoints in this function will hit when a GL call produces errors. 

![](https://raw.githubusercontent.com/aardvark-platform/aardvark.docs/master/data/wiki/debug.png)

You can now inspect and hopefully fix the broken code location.
