import { useLocation, useNavigate } from 'react-router'
import { ArrowLeftIcon } from '../components/icons'
import type { LegalDocument } from '../legal/documents'

type LegalDocumentPageProps = {
  document: LegalDocument
}

function LegalDocumentPage({ document }: LegalDocumentPageProps) {
  const navigate = useNavigate()
  const location = useLocation()

  // Opened in a new tab (no history inside the app) → go home instead of leaving the site.
  function goBack() {
    if (location.key === 'default') {
      navigate('/')
    } else {
      navigate(-1)
    }
  }

  return (
    <main className="flex min-h-svh flex-col px-6 pt-4 pb-8">
      <button
        type="button"
        aria-label="Go back"
        className="flex size-11 cursor-pointer items-center justify-center rounded-full bg-field"
        onClick={goBack}
      >
        <ArrowLeftIcon />
      </button>

      <h1 className="mt-6 font-heading text-[28px] leading-[1.15] font-bold tracking-[-0.6px]">
        {document.title}
      </h1>
      <p className="mt-2 text-[13px] text-muted">
        Sürüm {document.version} · Son güncelleme: {document.updatedAt}
      </p>

      <div className="mt-6 flex flex-col gap-6 text-[15px] leading-relaxed">
        {document.sections.map((section) => (
          <section key={section.title} className="flex flex-col gap-2">
            <h2 className="font-heading text-lg font-bold">{section.title}</h2>
            {section.paragraphs?.map((paragraph) => (
              <p key={paragraph}>{paragraph}</p>
            ))}
            {section.items && (
              <ul className="flex list-disc flex-col gap-1.5 pl-5">
                {section.items.map((item) => (
                  <li key={item}>{item}</li>
                ))}
              </ul>
            )}
          </section>
        ))}
      </div>
    </main>
  )
}

export default LegalDocumentPage
