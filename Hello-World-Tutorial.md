## Getting started
  
Clone the `aardvark.docs` repository and run `build` to install all packages:
```
> git clone https://github.com/aardvarkplatform/aardvark.docs.git
> cd aardvark.docs
> build
```

Open the source code in your favorite editor.
In this tutorial we use [Visual Studio Code](Visual-Studio-Code):
```
> code . src\HelloWorld\Program.fs
```

## Tutorial

### Init
Always initialize Aardvark's runtime system before doing anything else!!!

```fsharp
Ag.initialize(); Aardvark.Init()
```
Next, we create an OpenGL-based application and a simple render window.
```fsharp
use app = new OpenGlApplication()
let win = app.CreateSimpleRenderWindow()
win.Text <- "HelloWorld (aardvark.docs)"
```

### Colors and boxes
```fsharp
...
```

### Scene
```fsharp
...
```

### Run
```fsharp
...
```