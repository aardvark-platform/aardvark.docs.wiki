# Vectors

## Types
Built-in vector types have a simple naming pattern: `V[dim][elementtype]`

          | float64 | float32 | int64 | int32 
----------|---------|---------|-------|-------
**2-dim** | `V2d`   | `V2f`   | `V2l` | `V2i` 
**3-dim** | `V3d`   | `V3f`   | `V3l` | `V3i` 
**4-dim** | `V4d`   | `V4f`   | `V4l` | `V4i` 

## Constants

 V[234][dfli]. |                         | example            | value
---------------|-------------------------|--------------------|-----------------
`Zero`         | all elements zero       | `V3d.Zero`         | `(0.0, 0.0, 0.0)`
`One`          | all elements one        | `V2f.One`          | `(1.0f, 1.0f)`
`XAxis`        | x is 1, others 0        | `V2d.XAxis`        | `(1.0, 0.0)`
`YAxis`        | y is 1, others 0        | `V3d.YAxis`        | `(0.0, 1.0, 0.0)`
`ZAxis`        | z is 1, others 0        | `V3d.ZAxis`        | `(0.0, 0.0, 1.0)`
`WAxis`        | w is 1, others 0        | `V4d.WAxis`        | `(0.0, 0.0, 0.0, 1.0)`
`[OIPN]*`      | O..0, I..1, P..1, N..-1 | `V3d.IOI`          | `(1.0, 0.0, 1.0)`
               |                         | `V3d.POP`          | `(1.0, 0.0, 1.0)`
               |                         | `V3d.NIO`          | `(-1.0, 1.0, 0.0)`

## Construction

example | value
--------|---------
`V3d()`   | `(0.0, 0.0, 0.0)`
`V3d(3.5)`   | `(3.5, 3.5, 3.5)`
`V2d(1.2, 3.4)`   | `(1.2, 3.4)`
`V3d(V2d(1.2, 3.4), 5.6)` | `(1.2, 3.4, 5.6)`


## Operators and Properties

```fsharp
let a = V3d(10.0, 20.0, 40.0)
let b = V3d(2.5, 5.0, 7.5)

// arithmetic operators (+,-,*,/) always perform element-wise calculations
-a              // (-10.0, -20.0, -40.0)
0.2 * a         // (2.0, 4.0, 8.0)
a + b           // (12.5, 25.0, 47.5)
b - 0.5         // (2.0, 4.5, 7.0)
1.0 / a         // (0.1, 0.05, 0.025)

// dot product
a.Dot(b)        // 425.0
V3d.Dot(a, b)   // alternative syntax

// cross product
a.Cross(b)        // (-50.0, 25.0, 0.0)
V3d.Cross(a, b)   // alternative syntax

// normalization
a.Normalized      // normalized vector (length 1.0)

// length and norms
a.Length          // 45.8257569495584
a.LengthSquared   // 2100.0
a.Norm1           // 1-norm or Manhattan-norm; 70.0
a.Norm2           // 2-norm or Euclidean-norm; same as a.Length
a.NormMax         // maximum-norm; 40.0
a.NormMin         // minimum-norm; 10.0

// swizzle
a.YX              // V2d(20.0, 10.0)
a.XZYI            // V4d(10.0, 40.0, 20.0, 1.0)

```

# Matrices
