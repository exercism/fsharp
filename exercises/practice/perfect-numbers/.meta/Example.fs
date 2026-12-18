module PerfectNumbers

type Classification = Perfect | Abundant | Deficient

let sumOfFactors n =
    let factors =
        [for x in 1 .. int (sqrt (float n)) do
            if n % x = 0 then
                yield x
                if x <> n / x then yield n / x]

    List.sum factors - n

let classify n : Classification option = 
    match n with
    | x when x <= 0 -> None
    | _ ->
        match sumOfFactors n with
        | x when x = n -> Some Perfect
        | x when x < n -> Some Deficient
        | _ -> Some Abundant