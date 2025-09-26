# SeidelTest

`Triangulator.Triangulate` takes `IEnumerable<IEnumerable<Vector2>>`, where the `IEnumerable<Vector2>` at index 0 is the border of the shape 
and each subsequent `IEnumerable<Vector2>` is a hole within the shape.

`Triangulator.Triangulate` returns `List<Triangle>` which returns the ID of the three points that comprise it which is the same as the point's index
in a flattened array of the `Vector2`s passed in.