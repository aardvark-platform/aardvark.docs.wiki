# FShade attributes pass-through geometry-stage

To be able to pass attributes through the geometry stage without explicitly copying them, the input vertex has to hold the semantic "SourceVertexIndex" as an attribute. "SourceVertexIndex" allows to identify the connection of input and output attributes. 

```fsharp
type private vertex = {
    [<Position>]                p       : V4d
    [<SourceVertexIndex>]       vi      : int
    [<Color>]                   c       : V4d
}
 
 
let vs (input vertex) =
    vertex{
        return {
            p = input.p
            c = input.p
    }
 
 
let gs (line<vertex>) =
    triangle{
        yield { line.P0 with pos = V4d.IOO; vi = 0}     // color attribute is passed by from the first element of the line input
        yield { line.P0 with pos = -V4d.IOO; vi = 0}
        yield { line.P1 with pos = V4d.OIO; vi = 1}     // color attribute is passed by from the second element of the line  input
        yield { line.P1 with pos = -V4d.OIO; vi = 1}   
    }
 
 
let fs (input vertex) =
    fragment{
        return input.c
    }
```