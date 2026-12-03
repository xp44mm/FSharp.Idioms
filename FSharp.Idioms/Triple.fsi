namespace FSharp.Idioms

    ///三元组(x,y,z)
    module Triple =

        /// 第一分量
        val first: x: 'a * y: 'b * z: 'c -> 'a

        /// 前两分量
        val firstTwo: x: 'a * y: 'b * z: 'c -> 'a * 'b

        /// 最后分量
        val last: x: 'a * y: 'b * z: 'c -> 'c

        /// 最后两分量
        val lastTwo: x: 'a * y: 'b * z: 'c -> 'b * 'c

        /// 端点
        val bothEnds: x: 'x * y: 'y * z: 'z -> 'x * 'z

        /// 中点
        val middle: x: 'a * y: 'b * z: 'c -> 'b

        /// 把三个值合成三元组（应用式写法）
        val ofApp: x: 'a -> y: 'b -> z: 'c -> 'a * 'b * 'c
