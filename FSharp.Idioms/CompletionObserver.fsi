namespace FSharp.Idioms

    /// 完成信号观察者：收到 OnCompleted 时执行回调
    type CompletionObserver<'p> =
        interface System.IObserver<'p>

        /// 由完成回调创建
        new: complete: (unit -> unit) -> CompletionObserver<'p>

        /// 由 Action 创建
        static member from: lambda: System.Action -> CompletionObserver<'a>
