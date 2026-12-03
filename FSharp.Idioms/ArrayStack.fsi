namespace FSharp.Idioms

    /// 基于数组的栈式迭代器：start 为栈底，current 为游标
    type ArrayStack<'T> =

        /// 由数组创建
        new: items: 'T array -> ArrayStack<'T>

        /// 弹出指定数量的元素
        member pop: count: int -> unit

        /// current <- start
        member reset: unit -> unit

        /// 尝试移动到下一个元素
        member tryNext: unit -> 'T option

        /// 剩余元素个数
        member count: int

        /// 剩余元素为空
        member isEmpty: bool
