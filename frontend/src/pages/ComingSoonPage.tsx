type ComingSoonPageProps = {
  title: string
  description: string
}

function ComingSoonPage({ title, description }: ComingSoonPageProps) {
  return (
    <main className="flex h-full flex-col p-5">
      <h1 className="font-heading text-[30px] font-bold tracking-[-0.8px]">{title}</h1>
      <div className="flex flex-1 flex-col items-center justify-center gap-1 text-center">
        <p className="font-semibold">Coming soon</p>
        <p className="text-sm text-muted">{description}</p>
      </div>
    </main>
  )
}

export default ComingSoonPage