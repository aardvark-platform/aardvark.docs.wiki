This page is a central hub linking to all information necessary to program within the Aardvark platform, e.g. language resources, tutorials, and installation guides.

* What is aardvark media?
* What does it do?
* What it doesn't do?

# Functional Programming and F#

Aardvark is mainly programmed in F#, a functional programming language. Hence, it is often said one has to 'unlearn' imperative programming styles and object oriented thinking. [F# for Fun and Profit](https://fsharpforfunandprofit.com/) gives a great and complete overview of F# and also elaborates on [why](https://fsharpforfunandprofit.com/why-use-fsharp/) to use it. This is not about learning a new language, this is about evolving a new way to think, a new way to approach problems, and only ultimately expressing this in a new programming language.

Good starting points are the following two talks [functional design principles](https://fsharpforfunandprofit.com/fppatterns/) and [a functional approach to domain driven design](https://fsharpforfunandprofit.com/ddd/). After getting an idea about the functional paradigms we can dive more into the syntax and language functions covered in the written series.

For programming web-based GUI elements within the Aardvark platform, it is important to know your way around web technologies, such as, HTML, CSS, SVG, and JavaScript. There is no really useful complete tutorial resource for our needs, so we will explain these parts by example in later sections. For most of our visible UI parts we found [Semantic UI](https://semantic-ui.com/) very useful, but you could use any other UI library together with Aardvark.


# Unidirectional Data Flow

## ELM architecture
![ELM Architecture](https://image.ibb.co/jvYbzQ/architecture_ELM.png)

The execution model of every App in Aardvark.Media follows the same pattern of unidirectional data flow, known as the ELM architecture (also see [ELM](https://guide.elm-lang.org/architecture/)). It is most natural to start with the Model, which holds our data. The View describes how this data is visualized. In Aardvark.Media this either a DomNode (part of an html page) or a SceneGraph node (Sg) for 3D real-time rendering. The user can interact with what the view produces, e.g. clicking buttons or 3D objects, which in turn can generate an actions. These actions strive to change our data, e.g. the color of an object. Update specifies how these Actions change our data and generate a new model (immutable data). What we call an App is simply a combination of Model-Update-View and typically actions.

## Composition
![ELM Architecture](http://image.ibb.co/djsKKQ/nested.png)

The smallest GUI element in Aardvark.Media can be an app. Larger, more complex apps are simply composed together from smaller apps. It is quite natural that complex model types consist of more primitive models and acutally primitive datatypes on the lowest level. In later sections we will see how views, actions and update functions can easily be composed together to build powerful and maintainable Apps.

# 'Model-Update-View': Apps in Aardvark.Media

The following example shall lead us to all relevant topics to build powerful apps in Aardvark.Media combining 3D graphics and a web-based GUI in a declarative and functional way. We will render a couple of 3D objects and transform them with controls we write from scratch. This example demonstrates how the Model-Update-View paradigma works for generating web and 3D views and how to build powerful apps by composition. In the later chapters we we will demonstrate how our mod system and adaptive data structures handle change and are essential to tame complexity in larger apps.

## Building a Numeric Control
We will start out with a very simple app: we will build numeric control, which lets the user increment and decrement an integer value. We will approach this problem in the sequence of Model-Update-View, starting with the model. 

We simply build a record type holding our int value. For future use we also attribute it with 'DomainType'.

```fsharp
[<DomainType>]
type Model = { value : int }
```

Specifying update is a two-fold effort of first defining actions of what does our app do with the model ...

```fsharp
type Action = 
    | Increment
    | Decrement
```

... and second defining how do these actions actually affect our model.

```fsharp
let update (m : Model) (a : Action) =
    match a with 
        | Increment -> { m with value = m.value + 1 }
        | Decrement -> { m with value = m.value - 1 }                
```

The typical signature of update is Model->Action->Model, taking the current model and an action return an updated version of our model. Although, actions  can in principle come from anywhere our actions for now will originate from our app's UI, which we specify in the view function. Consequently, the view function defines how our model is visualized and how the user can manipulate the model via UI elements. 

First, we make two buttons using Aardvark.UI, one for decrementing and one for incrementing our model value.

```fsharp
button [clazz "ui button"; onClick (fun _ -> Increment)] [text "+"]
button [clazz "ui button"; onClick (fun _ -> Decrement)] [text "-"]
```

Besides the architecture of ELM we were also inspired by ELMs way of constructing DOM (Document Object Model) elements, such as divs, buttons, and unordered lists. This allows us to emit HTML code for our views directly from F# code. The code above roughly equivalents to:

```html
<button class="ui button" onClick=Increment()>+</button>
<button class="ui button" onClick=Decrement()>-</button>
```
You may notice that we write the 'class' attribute as 'clazz'. This is not because we are the cool kids, but naturally 'class' is a reserved keyword in F#. Most of the html and Aardvark.UI tags are 'elems' consisting of an attribute list and a child list, while 'voidelems' such as 'br' only have attributes. A list of all available tags can be found [here](https://rawgit.com/vrvis/aardvark.media/docs/docs/api/Aardvark.UI/aardvark-ui-static.html). The finished view function, also containing a visualization for our model, looks like the following:

```fsharp
let view (m : MModel) =
    require Html.semui ( 
        body [] (        
            [
                div [] [
                        button [clazz "ui button"; onClick (fun _ -> Increment)] [text "+"]
                        button [clazz "ui button"; onClick (fun _ -> Decrement)] [text "-"]
                        br []
                        text "my value:"
                        br []
                        Incremental.text (m.value |> Mod.map(fun x -> x.ToString()))
                    ]
            ]
        )
    )
```
'require Html.semui' enables the emitted html code to refer to web ressources such as css style sheets or javascript library. In this case we emit a script reference for our the UI styling library [Semantic UI](https://semantic-ui.com/). For now we ignore MModel, Incremental.text, and Mod.map which will be discussed in later sections.

At the bottom of our App code we put the individual parts together...
```fsharp
let app =
    {
        unpersist = Unpersist.instance        //ignore for now
        threads   = fun _ -> ThreadPool.empty //ignore for now
        initial   = { value = 0.0 }
        update    = update
        view      = view
    }

let start() = App.start app
```

...resulting in the following output:

![numeric control output](https://image.ibb.co/f3mH3a/Step1.png)

## Building a Vector Control

Our vector control shall allow us to manipulate XYZ of a 3D vector. Naturally, we want to reuse our previous example and just combine three numeric controls via composition. First, we build a composed VectorModel by using a record consisting of individual NumericModels for XY and Z. 

```fsharp
[<DomainType>]
type VectorModel = { 
    x : NumericModel
    y : NumericModel
    z : NumericModel
}
```

Our composed app now has a composed model and of course needs a composed action describing what our VectorControl can do. If we come accross an action in this control either xy or z is incremented or decremented. However, increment and decrement are already captured in the NumericControl.Action, so we don't need to specify that again. Since an action is either an update on x or on y or on z we our composed action is a union type. 

```fsharp
type Action = 
    | UpdateX of NumericControl.Action
    | UpdateY of NumericControl.Action
    | UpdateZ of NumericControl.Action
```

Looking at Model and Action, our VectorControl is quite stupid, it can't do anything by itself really. So unsurprisingly, our update method also just simply composes the update methods from NumericControl.

```fsharp
let update (m : VectorModel) (a : Action) =
    match a with
        | UpdateX a -> { m with x = NumericControl.update m.x a }
        | UpdateY a -> { m with y = NumericControl.update m.y a }
        | UpdateZ a -> { m with z = NumericControl.update m.z a }
```
We call update of the numeric control and hand it the relevant part of our composed model, e.g. the X coordinate. The match on UpdateX unpacks the composed action a and we can directly pass a NumericControl.Action to update. Update return a new NumericModel which we then use to update the VectorModel.

Such pure composition apps are quite frequent, for instance when making a property control consisting of numeric, bool, and string values, or when making a sidebar app consisting of multiple property apps. But often apps also add their own Actions, in this case we could add Normalize or Reset to our VectorControl.
```fsharp
type Action = 
    | UpdateX of NumericControl.Action
    | UpdateY of NumericControl.Action
    | UpdateZ of NumericControl.Action
    | Normalize
    | Reset

let update (m : VectorModel) (a : Action) =
    match a with
        | UpdateX a -> { m with x = NumericControl.update m.x a }
        | UpdateY a -> { m with y = NumericControl.update m.y a }
        | UpdateZ a -> { m with z = NumericControl.update m.z a }
        | Normalize -> 
                let v = V3d(m.x.value,m.y.value,m.z.value)
                v.Normalized |> toVectorModel                                
        | Reset -> VectorModel.initial
```

Before starting with the view we will adapt the viewing code of the NumericControl. In the way we programmed it above it is not very suitable to be stacked together into a VectorControl. That being said, a composing app is responsible for how the composed parts should be viewed together.

```fsharp
let view' (m : MNumericModel) =
    require Html.semui (         
        table [][ 
            tr[] [
                td[] [a [clazz "ui label circular Big"] [Incremental.text (m.value |> Mod.map(fun x -> " " + x.ToString()))]]
                td[] [
                    button [clazz "ui icon button"; onClick (fun _ -> Increment)] [text "+"]
                    button [clazz "ui icon button"; onClick (fun _ -> Decrement)] [text "-"]                                        
                ]
            ]
        ]        
    )
```
This is our updated view function view', which uses an html table to align things more neatly. The result looks like this: 

![improved numeric control](https://image.ibb.co/gXKwG5/Step1_impr.png)

Our VectorControl's view function should now call the individual NumericControl view functions and put them in a nice table layout.

```fsharp
let view (m : MVectorModel) =
    require Html.semui (             
        div[][
            table [] [
                tr[][
                    td[][a [clazz "ui label circular Big"][text "X:"]]
                    td[][NumericControl.view' m.x |> UI.map UpdateX]
                ]
                tr[][
                    td[][a [clazz "ui label circular Big"][text "Y:"]]
                    td[][NumericControl.view' m.y |> UI.map UpdateY]
                ]
                tr[][
                    td[][a [clazz "ui label circular Big"][text "Z:"]]
                    td[][NumericControl.view' m.z |> UI.map UpdateZ]
                ]              
                tr[][
                    td[attribute "colspan" "2"][
                        div[clazz "ui buttons small"][
                            button [clazz "ui button"; onClick (fun _ -> Normalize)] [text "Norm"]
                            button [clazz "ui button"; onClick (fun _ -> Reset)] [text "Reset"]
                        ]
                    ]
                ]
            ]               
        ]
    )
```
Everything looks quite familiar, except for UI.map. The view function of the VectorControl is supposed to return DomNode<Action>, while NumericControl.view' returns a DomNode<NumericControl.Action> resulting in a type mismatch. UI.map resolves this problem by lifting the action type of the subapp to the action type of the composing app by simply mapping it to the respective composing action.
    
![VectorControl](http://image.ibb.co/c3MFR5/vectorcontrol.png)

The deep nesting of domnodes results from the quite cumbersome way to specify tables in html. Further, the vector control is probably not the most elegant control you have ever seen. However, we will stick to the this level of verbosity for explanatory reasons. Using the UI primitives of Aardvark.Media results in something more like this:

```fsharp
Html.SemUi.accordion "Scale" "Expand" true [
    div [] [Vector3d.view model.scale |> UI.map V3dMessage]
]
```

![nice vector control](https://i.imgur.com/kb9yfB2.png)

In this chapter we covered how the meaning of model-update-view and how apps look in Aardvark.Media. We built a small app from scratch and compose a more powerful app from that. We further illustrated how to use domnodes which ultimately emit html and javascript code for our GUI.

# Incremental Evaluation

When naively implementing the ELM architecture illustrated above we redraw execute the whole view function on every update of the model. This does not scale well with larger DOM trees, larger SceneGraphs, nor high frequency updates, such as camera movement. We actually want to only update those parts of the scene which have actually changed - incremental updates.

![incremental elm loop](http://image.ibb.co/cTDUm5/Incremental.png)

Aardvark.Rendering is a powerful rendering engine which supports incremental updates of 3D scenes, while Aardvark.Media does the same thing for DomNodes. We will not go into details here (refer to publications) but at the heart of all this is the Mod System. Instead of specifying on how to react to change explicitly a dependency can be create between the a data field in the model and a visual representation, e.g. a color : C4b and the rendering color of an Sg.Cube.

![incremental elm loop with code](http://image.ibb.co/npvgzQ/Incremental2.png)

* mods
* adaptive

* MModels for 3D view
* MModels for GUI views (AttributeMaps)
* adaptive pendants of datastructures (alist, aset, amap, ...)

## Scaling 3D Objects

# Setting up Aardvark

## Aardvark Architecture/ Repositories (not all, just renderer, media/UI, applications)

* Hands On with Aardvark
* Development Environment
* Development Tools

## Tools / Concepts

* Git
* Paket
  * build
  * build -install
