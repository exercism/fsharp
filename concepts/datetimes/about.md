# About

A `DateTime` in F# is an immutable object that contains both date _and_ time information. The date and time information can be accessed through its built-in [properties][properties].

Manipulating a `DateTime` can be done by calling one of its [methods][methods]. As `DateTime` values can never change after having been defined, all methods that appear to modify a `DateTime` will actually return a new `DateTime`.

Comparing `DateTime` instances can be done using the default comparison operators (`<`, `>`, etc.). The current date (and time) can be retrieved through the `DateTime.Now` property.

An important aspect of dates in F# is that they are culture-dependent. As such, any `DateTime` method that deals with `string`s will be dependent on the current culture. This includes the [`DateTime.Parse()` method][parse] that parses a `string` to a `DateTime`, as well as the `DateTime` class' [`ToString()` method][to-string] that converts a `DateTime` to a `string`.

When using a `DateTime` in a `sprintf` call, instead of manually converting the `DateTime` to a `string` and using the `%s` string placeholder, one can use the [`%O` placeholder][object-placeholder], which will automatically convert the `DateTime` to its `string` value.

[parse]: https://learn.microsoft.com/en-us/dotnet/api/system.datetime.parse#system-datetime-parse(system-string)
[operators]: https://learn.microsoft.com/en-us/dotnet/api/system.datetime#operators
[properties]: https://learn.microsoft.com/en-us/dotnet/api/system.datetime#properties
[to-string]: https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tostring
[object-placeholder]: https://fsharpforfunandprofit.com/posts/printf/#formatting-for-dummies
[methods]: https://learn.microsoft.com/en-us/dotnet/api/system.datetime#methods
