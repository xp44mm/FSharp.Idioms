namespace FSharp.Idioms

    /// 函数式编程中的标准模式：结果要么是左值，要么是右值
    type Either<'Left,'Right> =
        | Left of 'Left
        | Right of 'Right

    /// 左右同类型版本，两个分支的类型相同
    type Either<'T> = Either<'T,'T>

    module Either =

        /// 获取值：左右分支取出共同的类型
        val value: e: Either<'T> -> 'T

        /// 取左值；右分支返回 None
        val tryLeft: e: Either<'a,'b> -> 'a option

        /// 取右值；左分支返回 None
        val tryRight: e: Either<'a,'b> -> 'b option
