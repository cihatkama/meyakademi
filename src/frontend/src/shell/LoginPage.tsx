import { TextField } from '@/shared/ui/TextField';
import { ReadinessStatus } from './ReadinessStatus';
import { shellTexts } from './texts.tr';

const texts = shellTexts.login;

/** İskelet: kimlik doğrulama A4.1'de gelir. Alanlar kapalıdır, hiçbir veri gönderilmez. */
export function LoginPage() {
  return (
    <>
      <h1>{texts.title}</h1>
      <p className="notice" id="login-notice">
        {texts.notice}
      </p>
      <form className="card" aria-describedby="login-notice">
        <fieldset disabled>
          <TextField label={texts.userName} name="userName" autoComplete="username" />
          <TextField label={texts.password} name="password" type="password" autoComplete="current-password" />
          <button type="submit">{texts.submit}</button>
        </fieldset>
      </form>
      <ReadinessStatus />
    </>
  );
}
