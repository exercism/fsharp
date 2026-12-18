module PalindromeProducts

let isPalindrome n = 
    let mutable current = n / 10
    let mutable result = n % 10
    while(current > 0) do
        result <- result * 10 + current % 10
        current <- current / 10

    result = n

let private factorPairs minFactor maxFactor product =
    [for x in minFactor .. int (sqrt (float product)) do
        if product % x = 0 && product / x <= maxFactor then
            yield x, product / x]

let private firstPalindrome minFactor maxFactor products =
    if minFactor > maxFactor then
        invalidArg "minFactor" "min must be <= max"

    let palindrome =
        products
        |> Seq.filter isPalindrome
        |> Seq.map (fun product -> product, factorPairs minFactor maxFactor product)
        |> Seq.tryFind (fun (_, factors) -> not (List.isEmpty factors))

    match palindrome with
    | Some (product, factors) -> (Some product, factors)
    | None -> (None, [])

let largest minFactor maxFactor =
    seq { maxFactor * maxFactor .. -1 .. minFactor * minFactor }
    |> firstPalindrome minFactor maxFactor

let smallest minFactor maxFactor =
    seq { minFactor * minFactor .. maxFactor * maxFactor }
    |> firstPalindrome minFactor maxFactor
