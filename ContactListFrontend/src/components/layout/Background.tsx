export function Background() {
  return (
    <div aria-hidden="true" className="pointer-events-none fixed inset-0 -z-10 overflow-hidden">
      <div className="absolute -top-[360px] left-1/2 h-[760px] w-[1100px] -translate-x-1/2 rounded-full bg-[radial-gradient(closest-side,rgba(59,130,246,0.33),rgba(37,99,235,0.13)_45%,rgba(6,10,19,0)_100%)] blur-[40px]" />
      <div className="absolute top-[180px] -right-[260px] size-[620px] rounded-full bg-[radial-gradient(closest-side,rgba(56,189,248,0.13),rgba(6,10,19,0)_100%)] blur-[60px]" />
    </div>
  )
}
