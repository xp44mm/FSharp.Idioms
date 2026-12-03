namespace FSharp.Idioms

    /// 带当前位置的迭代器：每次 tryNext 前进一格
    type Iterator<'a> =

        /// 从序列创建迭代器
        new: sq: 'a seq -> Iterator<'a>

        /// 从枚举器创建迭代器
        new: enumerator: System.Collections.Generic.IEnumerator<'a> ->
               Iterator<'a>

        /// 前进一格；到头返回 None
        member tryNext: unit -> 'a option

        /// 当前元素；尚未前进时为 None
        member current: 'a option
