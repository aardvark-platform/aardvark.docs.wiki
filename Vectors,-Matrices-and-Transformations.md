## Vectors

### Types
Built-in vector types have a simple naming pattern: `V[dim][elementtype]`

          | float64 | float32 | int64 | int32 
----------|---------|---------|-------|-------
**2-dim** | `V2d`   | `V2f`   | `V2l` | `V2i` 
**3-dim** | `V3d`   | `V3f`   | `V3l` | `V3i` 
**4-dim** | `V4d`   | `V4f`   | `V4l` | `V4i` 

### Constants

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

### Construction

example | value
--------|---------
V3d()   | `(0.0, 0.0, 0.0)`
V3d(3.5)   | `(3.5, 3.5, 3.5)`
V2d(1.2, 3.4)   | `(1.2, 3.4)`
V3d(V2d(1.2, 3.4), 5.6) | (1.2, 3.4, 5.6)


### Operators

operator                  | example            | result
--------------------------|--------------------|-------------------
+ (element-wise)          | `V3d(1,2,3) + 5.0` | `(6.0, 7.0, 8.0)`
- (element-wise)          | `V3d(1,2,3) - 5.0` | `(-4.0, -3.0, -2.0)`
* (element-wise)          | `V3d(1,2,3) * 2.0` | `(2.0, 4.0, 6.0)`
/ (element-wise)          | `V3d(1,2,3) / 2.0` | `(0.5, 1.0, 1.5)`

## Matrices

### Creation

### Math

## Transformations

### Creation

### Math