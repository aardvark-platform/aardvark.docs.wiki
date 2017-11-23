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
        // vi = 0 -> all non-existing attributes are copied from the first input-vertex
        yield { line.P0 with pos = V4d.IOO; vi = 0}     
        yield { line.P0 with pos = -V4d.IOO; vi = 0}
        // vi = 1 -> all non-existing attributes are copied from the second input-vertex
        yield { line.P1 with pos = V4d.OIO; vi = 1}     
        yield { line.P1 with pos = -V4d.OIO; vi = 1}   
        // note that setting the indices in record-copies is actually unnecessary
        // since the input-vertices already have their corresponding indices
        // whenever a field is marked with the SourceVertexIndex attribute
    }
 
 
let fs (input vertex) =
    fragment{
        return input.c
    }
```