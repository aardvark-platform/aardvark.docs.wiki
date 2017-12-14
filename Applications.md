# Basics

# Common Questions

### Q: I would like to access the real OpenGL control implementation in my application in order to turn off incremental rendering.

### A: Either use GameWindow or use this code

```        
let control = win.Control.Implementation |> unbox<Aardvark.Application.WinForms.OpenGlRenderControl>
control.RenderContinuously <- true // disabled incremental rendering, i.e. renders in mainloop fassion
```

