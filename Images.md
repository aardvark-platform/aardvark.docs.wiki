## Creation

### Load from file

```csharp
var image = new PixImage<byte>(pathToImage);
```

### Load from memory

```csharp
var stream = new MemoryStream(byteArray);
var image = new PixImage<byte>(stream);
```
