namespace FSharp.Idioms

    /// 缓存迭代器，容量99
    type CircularBufferIterator<'a> =

        /// 从序列创建缓存迭代器
        new: source: 'a seq -> CircularBufferIterator<'a>

        /// 从枚举器创建缓存迭代器
        new: source: System.Collections.Generic.IEnumerator<'a> ->
               CircularBufferIterator<'a>

        /// 从缓存头部丢弃指定数量的元素
        member dequeue: count: int -> unit

        ///当前指针恢复到头部
        member reset: unit -> unit

        /// 缓存到尾部的时候，读取源序列，读取完序列，缓存移动到尾部
        member tryNext: unit -> 'a option
