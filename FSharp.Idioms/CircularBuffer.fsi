namespace FSharp.Idioms

    ///带当前指针的环形队
    type CircularBuffer<'T> =

        /// 创建可容纳 count 个元素的环形队列
        new: count: int -> CircularBuffer<'T>

        /// 由已有数组创建环形队列
        new: buffer: 'T array -> CircularBuffer<'T>

        /// 从头部出队指定数量的元素
        member dequeue: count: int -> unit

        /// 从尾部入队一个元素
        member enqueue: item: 'T -> unit

        /// current <- front
        member reset: unit -> unit

        /// 尝试移动到下一个元素
        member tryNext: unit -> 'T option

        /// 当前元素个数
        member count: int

        /// 队列为空
        member isempty: bool

        ///容量比背后数组长度少贰
        member isfull: bool
