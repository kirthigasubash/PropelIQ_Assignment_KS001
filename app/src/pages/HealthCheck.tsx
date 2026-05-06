const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000'

function HealthCheck() {
  return (
    <main className="flex min-h-screen flex-col items-center justify-center bg-gray-50 p-4">
      <div className="w-full max-w-md rounded-xl bg-white p-8 shadow-md text-center">
        <div className="mb-4 text-5xl" role="img" aria-label="check mark">
          ✅
        </div>
        <h1 className="mb-2 text-2xl font-bold text-gray-900">Service is running</h1>
        <p className="text-sm text-gray-500">
          API Base:{' '}
          <code className="rounded bg-gray-100 px-1 py-0.5 font-mono text-xs text-gray-700">
            {apiBaseUrl}
          </code>
        </p>
      </div>
    </main>
  )
}

export default HealthCheck
