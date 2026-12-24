export function ErrorCard() {
  return (
    <div className="flex h-64 w-full max-w-2xl items-center justify-center rounded-2xl border border-zinc-800 bg-zinc-900/50">
      <h2 className="text-center text-[3rem] font-bold text-rose-500">
        An error occurred!
        <br />
        <span className="text-xl">Try restart the page</span>
      </h2>
    </div>
  );
}
