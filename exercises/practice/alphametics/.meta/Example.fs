module Alphametics

let private letterWeights sign (word: string) =
    word
    |> Seq.rev
    |> Seq.mapi (fun place letter -> letter, sign * pown 10L place)

let private parse (equation: string) =
    let sides = equation.Split(" == ") |> Array.map (fun side -> side.Split(" + "))
    let words = Array.concat sides

    let weights =
        Seq.append (sides.[0] |> Seq.collect (letterWeights 1L)) (sides.[1] |> Seq.collect (letterWeights -1L))
        |> Seq.groupBy fst
        |> Seq.map (fun (letter, places) -> letter, places |> Seq.sumBy snd)
        |> Seq.sortByDescending (snd >> abs)
        |> Seq.toList

    weights, words |> Seq.map Seq.head |> set

let solve equation =
    let weights, nonZeroLetters = parse equation

    let rec assign total digits weights =
        match weights with
        | [] -> if total = 0L then Some Map.empty else None
        | (letter, weight) :: rest ->
            // The furthest from zero that the remaining letters can still bring back
            let reach = 9L * List.sumBy (snd >> abs) rest

            digits
            |> List.tryPick (fun digit ->
                let newTotal = total + weight * int64 digit

                if (digit = 0 && Set.contains letter nonZeroLetters) || abs newTotal > reach then
                    None
                else
                    assign newTotal (List.except [digit] digits) rest
                    |> Option.map (Map.add letter digit))

    assign 0L [0 .. 9] weights
