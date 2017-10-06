* [Aardvark.UI](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/api/Aardvark.UI/index.html)
         The most important bits are:
    * [The SceneGraph module](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/api/Aardvark.UI/aardvark-ui-f__sg-sg.html)
    * [UI Events](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/api/Aardvark.UI/aardvark-ui-events.html)
    * [Sg Events](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/api/Aardvark.UI/aardvark-ui-sg_events-sg.html)
    * [Incremental UI tags](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/api/Aardvark.UI/aardvark-ui-incremental.html)
    * [UI Tags](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/api/Aardvark.UI/aardvark-ui-static.html)
* [Aardvark.UI.Primitives](https://rawgit.com/wiki/aardvark-platform/aardvark.docs/docs/media/api/Aardvark.UI.Primitives/index.html)


Common problem with diffGenerator:

## Name clashes for generated types:
```
[<DomainType>]
type Tab = { name : string; url : string }

[<DomainType>]
type Tree2 = 
    | Vertical of Tree2 * Tree2
    | Horizontal of Tree2 * Tree2
    | Tab of Tab
```
Here for both the record Tab, as well as the union case Tab a type MTab is generated which results in a conflict. Resolution: Use a different name.