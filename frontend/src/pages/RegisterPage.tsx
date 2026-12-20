import { Link } from 'react-router'

function RegisterPage() {
  return (
    <main>
      <h1>Create your account</h1>
      <Link to="/login">Log in</Link>
    </main>
  )
}

export default RegisterPage