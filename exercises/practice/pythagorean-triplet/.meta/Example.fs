module PythagoreanTriplet

let tripletsWithSum sum = 
    [for x in 1 .. (sum / 3) do
        let squareX = x*x
        let z_plus_y = sum - x
        // x² = z² - y² = (z - y) * (z + y)
        if squareX % z_plus_y = 0 then
            let z_minus_y = squareX / z_plus_y
            let y = (z_plus_y - z_minus_y) / 2
            if x < y && (z_plus_y - z_minus_y) % 2 = 0 then
                yield (x, y, y + z_minus_y)]
