module BookStore

open System.Collections.Generic

let private costPerGroup groupSize =
    let discountPercentage =
        match groupSize with
        | 1 ->  0m
        | 2 ->  5m
        | 3 -> 10m
        | 4 -> 20m
        | 5 -> 25m
        | _ -> failwith "Invalid group size"

    8m * (groupSize |> decimal) * (100m - discountPercentage) / 100m

let private takeGroup size copies =
    copies
    |> List.mapi (fun i count -> if i < size then count - 1 else count)
    |> List.filter (fun count -> count > 0)
    |> List.sortDescending

let total books =
    let cheapest = Dictionary<int list, decimal>()

    let rec calculateTotalCost copies =
        match cheapest.TryGetValue copies with
        | true, cost -> cost
        | _ ->
            let cost =
                match copies with
                | [] -> 0m
                | _ ->
                    [1 .. List.length copies]
                    |> List.map (fun size -> costPerGroup size + calculateTotalCost (takeGroup size copies))
                    |> List.min

            cheapest.[copies] <- cost
            cost

    books
    |> List.countBy id
    |> List.map snd
    |> List.sortDescending
    |> calculateTotalCost
