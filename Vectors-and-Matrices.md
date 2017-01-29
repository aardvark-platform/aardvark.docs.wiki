# Data types
Vector types start with a capital **V**, followed by the dimension (**2**, **3**, or **4**) and the element type (**d**...float64, **f**...float32, **l**...int64, **i**...int32).

*Vector types* | float64 | float32 | int64 | int32
----------|---------|---------|-------|-------
**2-dim** | `V2d`   | `V2f`   | `V2l` | `V2i` 
**3-dim** | `V3d`   | `V3f`   | `V3l` | `V3i` 
**4-dim** | `V4d`   | `V4f`   | `V4l` | `V4i`

Matrix types start with a capital **M**, followed by the number of rows (**2**, **3**, or **4**), the number of columns (**2**, **3**, or **4**) and the element type (**d**, **f**, **l**, or **i**). See the following table for all available types.

*Matrix types* | float64 | float32 | int64 | int32
----------|---------|---------|-------|-------
**2x2** | `M22d`   | `M22f`   | `M22l` | `M22i` 
**2x3** | `M23d`   | `M23f`   | `M23l` | `M23i` 
**3x3** | `M33d`   | `M33f`   | `M33l` | `M33i`  
**3x4** | `M34d`   | `M34f`   | `M34l` | `M34i` 
**4x4** | `M44d`   | `M44f`   | `M44l` | `M44i`

# Construction

**vectors**

example                   | value
--------------------------|------------------
`V3d.Zero`                | `(0.0, 0.0, 0.0)`
`V3d.One`                 | `(1.0, 1.0, 1.0)`
`V3d.XAxis`               | `(1.0, 0.0, 0.0)`
`V3d.YAxis`               | `(0.0, 1.0, 0.0)`
`V3d.ZAxis`               | `(0.0, 0.0, 1.0)`
`V4d.WAxis`               | `(0.0, 0.0, 0.0, 1.0)`
`V3d.IOI`                 | `(1.0, 0.0, 1.0)`, where I is 1.0, and O is 0.0
`V3d.NOP`                 | `(-1.0, 0.0, 1.0)`, where P is +1.0, and N is -1.0
`V3d()`                   | `(0.0, 0.0, 0.0)`
`V3d(3.5)`                | `(3.5, 3.5, 3.5)`
`V2d(1.2, 3.4)`           | `(1.2, 3.4)`
`V3d(V2d(1.2, 3.4), 5.6)` | `(1.2, 3.4, 5.6)`

**matrices**

example                                | description
---------------------------------------|-----------------------
`M44d.Zero`                            | all elements zero
`M44d.Identity`                        | identity matrix
`M44d()`                               | all elements zero

**transformation matrices**

example                                | description
---------------------------------------|-----------------------
`M44d.Translation(dx, dy, dz)`         | translation
`M44d.Scale(s)`                        | uniform scale
`M44d.Scale(sx, sy, sz)`               | non-uniform scale
`M44d.RotationX(angleInRadians)`       | rotation around x-axis
`M44d.RotationY(angleInRadians)`       | rotation around y-axis
`M44d.RotationZ(angleInRadians)`       | rotation around z-axis
`M44d.Rotation(axis, angleInRadians)`  | rotation around specified axis
`M44d.Rotation(yaw, pitch, roll)`      | rotation given by yaw, pitch, and roll in radians
`M44d.ShearXY(factorX, factorY)`       | shear along x and y
`M44d.ShearXZ(factorX, factorZ)`       | shear along x and z
`M44d.ShearYZ(factorY, factorZ)`       | shear along y and z

# Operations

## Elements
```fsharp
let v = V3d(1.0, 2.0, 4.0)
let m = M33d(1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 0.0, 0.0, 1.0)

v.X     // 2.0
v.Y     // 4.0
v.Z     // 8.0
v.W     // 1.0

m.M01   // 2.0
m.M12   // 6.0

m.R0  // V3d(1.0, 2.0, 3.0); row0
m.R1  // V3d(4.0, 5.0, 6.0); row1
m.C0  // V3d(1.0, 4.0, 0.0); column0
m.C2  // V3d(3.0, 6.0, 1.0); column1
```

## Scalar/Vector
```fsharp
let v = V3d(1.0, 2.0, 4.0)

-v              // (-1.0, -2.0, -3.0)
v * 0.2         // (0.2, 0.4, 0.8)
0.2 * v         // (0.2, 0.4, 0.8)
v / 2.0         // (0.5, 1.0, 2.0)
2.0 / v         // (2.0, 1.0, 0.5)
v + 0.5         // (1.5, 2.5, 4.5)
0.5 + v         // (1.5, 2.5, 4.5)
v - 0.5         // (0.5, 1.5, 3.5)
0.5 - v         // (-0.5, -1.5, -3.5)
```
## Vector/Vector
```fsharp
let u = V3d(10.0, 20.0, 40.0)
let v = V3d(5.0, 10.0, 20.0)

u + v           // (15.0, 30.0, 60.0)
u - v           // (5.0, 10.0, 20.0)
u * v           // (50.0, 200.0, 800.0)
u / v           // (2.0, 2.0, 2.0)
```
## Dot product
```fsharp
let u = V3d(1.0, 0.0, 0.0)
let v = V3d(0.0, 1.0, 0.0)

u.Dot(v)        // 0.0
V3d.Dot(u, v)   // 0.0
```

## Cross product
```fsharp
let u = V3d(1.0, 0.0, 0.0)
let v = V3d(0.0, 1.0, 0.0)

u.Cross(v)        // (0.0, 0.0, 1.0)
V3d.Cross(u, v)   // (0.0, 0.0, 1.0)
```

## Normalization
```fsharp
let v = V2d(5.0, 0.0)

v.Normalized      // (1.0, 0.0)
```

## Length and Norms
```fsharp
let v = V2d(3.0, 4.0)

v.Length          // 5.0
v.LengthSquared   // 25.0
v.Norm1           // 7.0; 1-norm or Manhattan-norm
v.Norm2           // 25.0; 2-norm or Euclidean-norm; same as a.Length
v.NormMax         // 4.0; maximum-norm
v.NormMin         // 3.0; minimum-norm
```

## Abs, Floor, Ceil
```fsharp
let v = V3d(1.6, -2.3, 3.1)

v.Abs    // (1.6, 2.3, 3.1)
v.Floor  // (1.0, -3.0, 3.0)
v.Ceil   // (2.0, -2.0, 4.0)
```

## Swizzle
```fsharp
let v = V3d(3.0, 4.0, 5.0)

v.YX              // V2d(4.0, 3.0))
v.XZIY            // V4d(3.0, 5.0, 1.0, 4.0)
```

## Various
```fsharp
let v = V4d(2.0, 4.0, 8.0, 1.0)
let m = M33d(1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 0.0, 0.0, 1.0)

m.Adjoint           // [[5, -2, -3], [-4, 1, 6], [0, 0, -3]]
m.Det               // -3.0
m.InvTransformDir   
m.InvTransformPos
m.InvTransformPosProj
m.Inverse           // [[-1.66..., 0.66..., 1], [1.33..., -0.33..., -2], [0, 0, 1]]
m.Invertible        // true
m.IsIdentity
m.IsOrthogonal
m.IsOrthonormal
m.LuInverse() 
m.QrInverse()
m.Norm1             // 22.0
m.Norm2             // 9.5916630466254382
m.NormMax           // 6.0
m.NormMin           // 0.0
m.Singular          // false
m.Trace             // 7.0
m.Transform
m.TransformDir
m.TransformPos
m.TransformPosProj
m.TransformPosProjFull
m.Transposed        // [[1, 4, 0], [2, 5, 0], [3, 6, 1]]
m.TransposedTransform
m.TransposedTransformDir
m.TransposedTransformPos
```