This page is a central hub linking to all information necessary to program within the Aardvark platform, e.g. language resources, tutorials, and installation guides.

# Functional Programming and F#

Aardvark is mainly programmed in F#, a functional programming language. Hence, it is often said one has to 'unlearn' imperative programming styles and object oriented thinking. [F# for Fun and Profit](https://fsharpforfunandprofit.com/) gives a great and complete overview of F# and also elaborates on [why](https://fsharpforfunandprofit.com/why-use-fsharp/) to use it. This is not about learning a new language, this is about evolving a new way to think, a new way to approach problems, and only ultimately expressing this in a new programming language.

Good starting points are the following two talks [functional design principles](https://fsharpforfunandprofit.com/fppatterns/) and [a functional approach to domain driven design](https://fsharpforfunandprofit.com/ddd/). After getting an idea about the functional paradigms we can dive more into the syntax and language functions covered in the written series.

For programming web-based GUI elements within the Aardvark platform, it is important to know your way around web technologies, such as, HTML, CSS, SVG, and JavaScript. There is no really useful complete tutorial resource for our needs, so we will explain these parts by example in later sections. For most of our visible UI parts we found [Semantic UI] (https://semantic-ui.com/) very useful, but you could use any other UI library together with Aardvark.

# Unidirectional Data Flow

## ELM Architecture

[ELM Architecture](https://guide.elm-lang.org/architecture/)

## 'Model-Update-View': Apps in Aardvark

Similar to the ELM examples we will start out with a very simple app: we will build numeric control, which lets the user increment and decrement an integer value. We will approach this problem in the sequence of Model-Update-View, starting with the model. 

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

The syntax is quite similar to how ELM specifies view and translates directly to html elements, which roughly equivalents to:

```html
<button class="ui button" onClick=Increment()>+</button>
<button class="ui button" onClick=Decrement()>-</button>
```
Most of the html and Aardvark.UI tags are 'elems' consisting of an attribute list and a child list, while 'voidelems' such as 'br' only have attributes. The finished view function, also containing a visualization for our model, looks like the following:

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
For now we ignore MModel, Incremental.text, and Mod.map which will be discussed in later sections.


## Views in Aardvark

Besides the architecture of ELM we were also inspired by ELMs way of constructing DOM (Document Object Model) elements, such as divs, buttons, and unordered lists.

Compare ELM

```
div [class "ui"]
    [ button [ onClick Decrement ] [ text "-" ],
      button [ onClick Increment ] [ text "+" ],
      div [] [ text (toString model) ]
    ]
```

to Aardvark.UI

```
div [attribute "class" "ui"]
    [ button [ onClick Decrement ] [ text "-" ];
      button [ onClick Increment ] [ text "+" ];
      div [] [ Increment.text model ]
    ]
```

This allows us to emit HTML code for our views directly from F# code. A list of all available tags can be found [here](https://rawgit.com/vrvis/aardvark.media/docs/docs/api/Aardvark.UI/aardvark-ui-static.html).

(Example View Functions)

## Composing apps

## The Mod System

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
  * build -addsource
* myGet
