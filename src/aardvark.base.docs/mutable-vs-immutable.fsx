(*** hide ***)
#r @"..\Packages\Rx-Interfaces\lib\net45\System.Reactive.Interfaces.dll"
#r @"..\Packages\Rx-Core\lib\net45\System.Reactive.Core.dll"
#r @"..\Packages\Rx-Linq\lib\net45\System.Reactive.Linq.dll"
#r @"..\Packages\Aardvark.Base\lib\net45\Aardvark.Base.dll"
#r @"..\Packages\Aardvark.Base.FSharp\lib\net45\Aardvark.Base.TypeProviders.dll"
#r @"..\Packages\Aardvark.Base.FSharp\lib\net45\Aardvark.Base.FSharp.dll"
#r @"..\Packages\Aardvark.Base.Essentials\lib\net45\Aardvark.Base.Essentials.dll"
#r @"..\Packages\Aardvark.Base.Incremental\lib\net45\Aardvark.Base.Incremental.dll"
(** *)

(** 
# Abstract

Immutable often seems like a golden bullet in terms of complexity and programmability.
Since purely functional programming computes a fresh computer after each operation,
mixing mutablity and immutablity seems a nice idea (to get efficiency as well).
This article demonstrates the tension between mutable and immutable design and explores
the design space in the context of an editing application.

# Use case

Implement procedures for changing domain data and display the domain data. 
Crucially the examples require 2 levels of change in order to validate the solutions
in terms of functionality and extensibility.
An example is:

 - There is a set of point clouds
 - Point clouds can be added to the scene
 - Point clouds can be modified (e.g. union with another cloud)
 - The set of point clouds needs to be rendered.

Our analogous toy example uses sets of ``char`` instead of point cloud data strctures.

# Methodology

We start by modelling our domain and present a mutable implementation (just for reference).
Given this we derive a purely functional implementation.
After this we 'enrich' the functional implementation with a single mutable operation and
analyze its effects.
At the end we demonstrate how to the problem can be solved by using 'adaptive functional programming'.

# Implementations

## The imperative way is the right way
*)

(*** hide ***)
open System.Collections.Generic
open System.Threading.Tasks
open System.Threading
open System

module Map =
    let update f k map =
        let v = Map.find k map
        Map.add k (f v) map

module CSet =
    open Aardvark.Base.Incremental
    let toASet (a : cset<_>) = a :> aset<_>
module CMap =
    open Aardvark.Base.Incremental
    let toAMap (a : cmap<_,_>) = a :> amap<_,_>
    let toASet (a : cmap<_,_>) = (toAMap a).ASet

(** *)

module Imperative = 

    open System.Linq

    type PointSet() =
        let content = List<char>()
        member x.AddPoint(c) = content.Add c
        member x.RemovePoint(c) = content.Remove c
        member x.Render() =
            [ for c in content do yield c ]

    type PointSets() =
        let content = List<PointSet>()
        member x.AddPointSet(ps) = content.Add ps
        member x.RemovePointSet(ps) = content.Remove ps
        member x.PointSets = content 
        member x.Render() =
            [ for ps in content do
                yield! ps.Render() ]

    // ..... here comes trivial but long code...

(** 

Clearly this implementation does not provide undo/redo and is inefficient,
since the rendering result needs to be recomputed converatively each frame
since we don't know if something was modified by the program logic.

## The functional way is the right way

*)

module Functional =
    type PointSet  = { points    : Set<char> } // Immatable set of F#.Core
    type PointSets = { pointSets : Map<string, PointSet> } // Immutable Map!

    type Scene = ref<PointSets>  // the program contains one single mutable variable 

    // adds a point to a given point set
    let addPoint p { points = points } = { points = Set.add p points}

    let render (p : PointSet) : list<char> =
        Set.foldBack (fun s xs -> s::xs) p.points []

    let renderAll (ps : PointSets) : list<char> = 
        [ for (k,v) in ps.pointSets |> Map.toSeq do yield! render v ]


    let undoRedo = Stack() // mutable structure for logging 

    // for tracking modifications, introduce combinator which modifies the world and logs the snapshots
    let performOp f (s : Scene) =
        undoRedo.Push !s  // add current snapshot
        let r = f !s  //dereference current scene
        s := r        //assign new value

    let undo (s : Scene) =
        let old = undoRedo.Pop()
        s:=old
     
    let renderNow (s : Scene) =
        printfn "%A" (!s |> renderAll)

    let emptyPointSet = { points = Set.empty; }
    let scene0 = { pointSets = ["ps1",emptyPointSet] |> Map.ofList  }  // contains one point set with no points
    let sceneIO = ref scene0
    renderNow sceneIO // prints []

    // Operation type 1: update inner point cloud
    performOp (fun s ->
        { pointSets = Map.update (fun ps -> addPoint 'a' ps) "ps1" s.pointSets }
    ) sceneIO
    renderNow sceneIO // prints ['a']

    // Operation type 2: add a point cloud
    performOp (fun s ->
        { pointSets = Map.add "ps2" (addPoint 'c' emptyPointSet) s.pointSets }
    ) sceneIO
    renderNow sceneIO // prints ['a';'c']

    // Operation type 1: update inner point cloud
    performOp (fun s ->
        { pointSets = Map.update (fun ps -> addPoint 'b' ps) "ps1" s.pointSets }
    ) sceneIO
    renderNow sceneIO // prints ['a';'b';'c']

    undo sceneIO
    renderNow sceneIO // prints ['a';'c']

    undo sceneIO
    renderNow sceneIO // prints ['a']

(** 

Observations:

- Domain model is clear. the data types alone show all necessary information, all functions
  operating on the data can either float around or can be organized in modules.
  But since there is no state, member functions (OOP) do not make much sense.
- Nothing, really nothing can be updated. all operations end in modifcation of scene reference
- Undo redo just works
- One needs a way to navigate to positions where to modify something. Here i used names for
  point clouds. this required me to modify the domain model to reflect this change.
  There are more sophisticated methods for naviating in immutable structures.
  E.e. Zippers [1] or Functional references, i.e. lenses [2] 
- Rendering needs to be performed from scratch, each time sceneIO ref changes (same as in the imperative solution)
- The approach invalidates all known techniques for implementing interaction (all approaches based on side effects ->
  the only known valid approach is Functional Reactive Programming.
- The approach is not well-suited for being used from C#. F# has some limited support for purely functional programming,
  but C# technically resides on C++ level, i.e. you need to copy construct all your self.
- In general this purely functional technique involves ``log n`` slowdown of algorithms.

[1] https://www.st.cs.uni-saarland.de/edu/seminare/2005/advanced-fp/docs/huet-zipper.pdf

[2] http://www.cs.cornell.edu/~jnfoster/papers/jnfoster-dissertation.pdf


Can we solve this by modifying the approach slightly by being less pure and more sideffecting?

## The mixed way is the right way
*)

module FunctionalImperative =
    type PointSet  = { points    : Set<char> } // Immatable set of F#.Core
    type MutablePoints = { mpoints : ref<PointSet> }     // Mutable wrapper for immutable data
    type PointSets = { pointSets : List<MutablePoints> } // Mutable list

    type Scene = ref<PointSets>  // all is mutable till we arrive at point sets
    
    // undo/redo just died. for structural changes, i.e. adding/removing point clouds
    // undo/redo actions (with sideffects) need to be maintained.

(**
We just got worst of both worlds. Slow immutable data-structures (potential log n blowup),
and no undo/redo.

![alt text](pics/functional.jpg)

Can we do better?
## Is there only black and white?
*)

module FunctionalImperative2 =
    type PointSet  = { points    : Set<char> }        // Immatable set of F#.Core
    type MutablePoints = { mpoints : ref<PointSet> }  // Mutable wrapper for immutable data
    type PointSets = { pointSets : Map<string, MutablePoints> } // Immutable Map!

    type Scene = ref<PointSets>  // the program contains one single mutable variable 

    // adds a point to a given point set
    let addPoint p (points : MutablePoints) = 
        let oldPc = !points.mpoints
        let updatedPc = { points = Set.add p oldPc.points}
        points.mpoints := updatedPc

    // we can do undo/redo on MutablePoints just like in sceneIO in the functional approach
    
    let ps1 = { mpoints = ref { points = Set.empty }}
    let scene0 = { pointSets = ["ps1", ps1] |> Map.ofList }

    let () = addPoint 'a' (Map.find "ps1" scene0.pointSets) 
    // ups, adding a point resulted in unit value, since swallowed in sideffect
    // when adding point clouds we still have snapshotting but for point adds we lost undo redo
    // however we solved the efficiency problem. we can introce a render cache in MutablePoints
    type Cache = unit // placeholder
    type MutablePointsCached = { mpoints : ref<PointSet>; renderCache : Cache; undoRedo : Stack<PointSet> }  

    // the scene now also needs an undoRedo stack, i.e. each undo redo stack manages its own
    // immutable data

    // Let's say we want to have a render cache at pointSets level.
    // Let us do the same trick as for MutablePointsCached
    type PointSetsCached = { pointSets : Map<string, MutablePoints>; renderCache : Cache }
    // FAIL. mutable points mutate transparently and no cache can be maintained here (without callback hell)

(** 
Observations:

 - no global undo/redo 
 - each data structure level can perform caching
 - caching does not compose on multiple levels
 - feels a bit like an engineering approach

Is this mutation worth the trouble?

Some yet unordered thoughs:
Having purely functional data-structures has often additional cost ``log n`` in runtime and much worse
GC behaviour.
The design seems nice, but exactly where immutability is free
(there are much less point clouds than points in immutable point clouds),
we give up on functional and start mutating things.
However, seemingly, the approach provides potential for (ad-hoc) incremental evaluation. 
Depending on the cost of render caches for point clouds we can achieve speedups.
If, given a new PointSet, the construction of a render cache is expensive we still have
bad performance. Also, if we have unlimited undo,redo - how do those caches work?
Effectively those caches need to be rebuilt on each operation. 
All caching, undo redo management etc needs to be programmed manually. In case of 
purely functional this manually is free. 

## The adaptive way is the right way

*)

(*** hide ***)
module UndoRedo =

    open System
    open System.Collections
    open System.Collections.Generic
    open Aardvark.Base.Incremental
    open System.Diagnostics
    open System.Linq

    type ISnapshot =
        abstract member Restore : unit -> unit

    type ISnapshotThingy =
        abstract member NewSnapshot : unit -> ISnapshot

    type Snapshot(inner : list<ISnapshot>) =
        member x.Restore() =
            for i in inner do i.Restore()

        member x.Count = List.length inner


        interface ISnapshot with
            member x.Restore() = x.Restore()


    type UndoRedoScope() =
        let dirty = HashSet<ISnapshotThingy>()

        member x.Changed(o : ISnapshotThingy) =
            lock dirty (fun () -> dirty.Add o |> ignore)

        member x.Snapshot() =
            let dirty =
                lock dirty (fun () ->
                    let res = dirty.ToArray()
                    dirty.Clear()
                    res |> Array.toList
                )

            dirty
                |> List.map (fun d -> d.NewSnapshot() )
                |> Snapshot


    [<AutoOpen>]
    module ScopeExtensions =

        open Aardvark.Base

        type UndoRedoModRef<'a>(scope : UndoRedoScope, value : 'a) =
            inherit Aardvark.Base.Incremental.Mod.AbstractMod<'a>()

            let mutable value = value

            member x.Value
                with get() = value
                and set v =
                    value <- v
                    scope.Changed x
                    x.MarkOutdated()

            interface ISnapshotThingy with
                member x.NewSnapshot() =
                    let v = x.GetValue()
                    { new ISnapshot with member y.Restore() = x.Value <- v }
    

            interface IModRef<'a> with
                member x.Value
                    with get() = value
                    and set v = x.Value <- v

            override x.Compute() =
                value


        type UndoRedoScope with
            member x.initMod (v : 'a) = 
                let res = UndoRedoModRef(x, v)
                x.Changed res
                res :> IModRef<_>


    module SimpleTest =
    
        let run() =
            let scope = UndoRedoScope()

            let m = scope.initMod 10
            let d = m |> Mod.map (fun a -> a * 2)
            d |> Mod.force |> printfn "d = %A"


            // create a snapshot
            let s0 = scope.Snapshot()


            // change the system a little
            transact (fun () ->
                Mod.change m 1000
            )
            d |> Mod.force |> printfn "d = %A"

            // create a second snapshot
            let s1 = scope.Snapshot()

            // restore s0
            transact (fun () -> s0.Restore())
            d |> Mod.force |> printfn "s0: d = %A"
        
            // restore s1
            transact (fun () -> s1.Restore())
            d |> Mod.force |> printfn "s1: d = %A"


(** *)

module Adaptive =
    open Aardvark.Base
    open Aardvark.Base.Incremental

    open UndoRedo

    type PointSet  = { points    : cset<char> } 
    type PointSets = { pointSets : cmap<string,PointSet> } 
    
    let renderAdaptive (p : PointSets) =
        aset {
            for (name,ps) in AMap.toASet p.pointSets do
                for p in CSet.toASet ps.points do
                    yield p
        }

    let scope = UndoRedoScope()

    let points = { points = CSet.empty }
    let scene = { pointSets = CMap.ofList ["ps1", points] }

    let renderedScene = renderAdaptive scene |> ASet.toMod

    // type 1 change (add point)
    transact (fun () -> CSet.add 'a' points.points)
    printfn "%A" (Mod.force renderedScene)  // prints ['a']

    let snapshot = scope.Snapshot()
    
    // type 2 change (add pointSet)
    let newPs = { points = CSet.ofList ['b'] }
    transact (fun () -> CMap.add "ps2" newPs scene.pointSets)
    printfn "%A" (Mod.force renderedScene)  // prints ['a';'b]

    // type 1 change (add point)
    transact (fun () -> CSet.add 'c' points.points)
    printfn "%A" (Mod.force renderedScene)  // prints ['a';'b';'c']

    transact (fun () -> snapshot.Restore()) // adaptively restore snapshot
    printfn "%A" (Mod.force renderedScene)  // prints ['a']


(** 
Observations:

 - the solution seems perfect. consice, with incremental evaluation intrinsic and undo/redo support.
 - the approach has proven wrong in practice, since all interaction logics needs to modify stuff via transact and
   change.
 - Concurrency and parallelization is a problem.
 - Although functional snapsnots can be derived automatically and incrementally, those snapshots at first provide
   no sharing (as in the purely functional approach.

## Delayed sideeffects for the adaptive approach

*)

module PersistentAdaptive =
    open Aardvark.Base
    open Aardvark.Base.Incremental

    module PersistentAdaptive =
        let updateActions = List<unit->unit>()
        let updateAll () =
            transact (fun () -> 
                for a in updateActions do
                    a()
            )

    type pref<'a> = { m : IModRef<'a>; v : 'a; }
    module PRef =
        let init v = { m = Mod.init v; v = v }
        let set (p : pref<'a>) (v : 'a) = 
            PersistentAdaptive.updateActions.Add(fun () -> Mod.change p.m v)
            { p with  v = v }
        let update (p : pref<'a>) f =
            let r = f p.v
            set p r

    type pmap<'k,'v when 'k : equality and 'k : comparison> = 
        { c : cmap<'k,'v>; map : Map<'k,'v>; }
    module PMap =
        let ofList xs = { c = CMap.ofList xs;  map = Map.ofList xs }
        let empty () = ofList []
        let add k v pmap = 
            PersistentAdaptive.updateActions.Add(fun () -> CMap.add k v pmap.c )
            { pmap with map = Map.add k v pmap.map }
        let update (f : 'v -> 'v) (k : 'k) pmap = 
            let v = f (Map.find k pmap.map)
            PersistentAdaptive.updateActions.Add(fun () -> CMap.remove k pmap.c |> ignore; CMap.add k v pmap.c )
            { pmap with map = Map.update f k pmap.map }

    type pset<'a when 'a : comparison > = { c : cset<'a>; set : Set<'a>;  }
    module PSet =
        let ofList xs = { c = CSet.ofList xs; set = Set.ofList xs }
        let empty () = ofList []
        let add v pset = 
            PersistentAdaptive.updateActions.Add(fun () -> CSet.add v pset.c |> ignore )
            { pset with set = Set.add v pset.set }


    type PointSet  = { points    : pset<char> } 
    type PointSets = { pointSets : pmap<string,PointSet> } 


    type Scene = pref<PointSets>  // the program contains one single mutable variable 

    // adds a point to a given point set
    let addPoint p { points = points } = { points = PSet.add p points }

    let render (p : PointSet) : list<char> =
        Set.foldBack (fun s xs -> s::xs) p.points.set []

    let renderAll (ps : PointSets) : list<char> = 
        [ for (k,v) in ps.pointSets.map |> Map.toSeq do yield! render v ]

    let renderAdaptive (s : pref<PointSets>) =
        aset {
            let! s = s.m
            for (name,ps) in s.pointSets.c |> AMap.toASet do 
                for p in CSet.toASet ps.points.c do
                    yield p
        }

    let emptyPointSet  () = { points = PSet.empty (); }
    let scene0 = { pointSets = ["ps1",emptyPointSet ()] |> PMap.ofList  }  // contains one point set with no points
    let sceneRef = PRef.init scene0
    let adaptiveRenderResult = renderAdaptive sceneRef |> ASet.toMod
    printfn "%A" (Mod.force adaptiveRenderResult) // []

    // type 1 change.
    PRef.update sceneRef (fun s -> { s with pointSets = PMap.update (fun ps -> addPoint 'a' ps) "ps1" s.pointSets })

    PersistentAdaptive.updateAll ()
    printfn "%A" (Mod.force adaptiveRenderResult) // ['a']

    PRef.update sceneRef (fun s -> { pointSets = PMap.add "ps2" (addPoint 'c' (emptyPointSet ())) s.pointSets } )

    PersistentAdaptive.updateAll ()
    printfn "%A" (Mod.force adaptiveRenderResult) // ['a';'c']