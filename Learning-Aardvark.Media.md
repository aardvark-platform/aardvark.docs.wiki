This page is a central hub linking to all information necessary to program within the Aardvark platform, e.g. language resources, tutorials, and installation guides.

* What is aardvark media?
* What does it do?
* What it doesn't do?

# Functional Programming and F#

Aardvark is mainly programmed in F#, a functional programming language. Hence, it is often said one has to 'unlearn' imperative programming styles and object oriented thinking. [F# for Fun and Profit](https://fsharpforfunandprofit.com/) gives a great and complete overview of F# and also elaborates on [why](https://fsharpforfunandprofit.com/why-use-fsharp/) to use it. This is not about learning a new language, this is about evolving a new way to think, a new way to approach problems, and only ultimately expressing this in a new programming language.

Good starting points are the following two talks [functional design principles](https://fsharpforfunandprofit.com/fppatterns/) and [a functional approach to domain driven design](https://fsharpforfunandprofit.com/ddd/). After getting an idea about the functional paradigms we can dive more into the syntax and language functions covered in the written series.

For programming web-based GUI elements within the Aardvark platform, it is important to know your way around web technologies, such as, HTML, CSS, SVG, and JavaScript. There is no really useful complete tutorial resource for our needs, so we will explain these parts by example in later sections. For most of our visible UI parts we found [Semantic UI](https://semantic-ui.com/) very useful, but you could use any other UI library together with Aardvark.


# ELM Architecture

[ELM Architecture](https://guide.elm-lang.org/architecture/)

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
'require Html.semui' enables the emitted html code to refer to web ressources such as css style sheets or javascript library. In this case we emit a script reference for our the UI styling library [Semantic UI](https://semantic-ui.com/). For now we ignore MModel, Incremental.text, and Mod.map which will be discussed in later sections. This is the result of Step1:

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


## Scaling 3D Objects

# The Mod System

* mods
* adaptive

* MModels for 3D view
* MModels for GUI views (AttributeMaps)
* adaptive pendants of datastructures (alist, aset, amap, ...)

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
