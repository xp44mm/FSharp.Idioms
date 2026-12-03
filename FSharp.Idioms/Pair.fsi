module FSharp.Idioms.Pair

/// 交换二元组的分量
val swap: x: 'a * y: 'b -> 'b * 'a

/// 把两个值合成二元组（应用式写法）
val ofApp: x: 'a -> y: 'b -> 'a * 'b

/// 把两个值合成二元组，顺序与参数相反
val revApp: x: 'a -> y: 'b -> 'b * 'a

/// 把两个值合成二元组，顺序与参数相反（revApp 的别名）
val append: x: 'a -> y: 'b -> 'b * 'a

/// 把两个值按参数顺序合成二元组（ofApp 的别名）
val prepend: x: 'a -> y: 'b -> 'a * 'b
