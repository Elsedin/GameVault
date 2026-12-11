/**
 * returnUrl: the page the user returns to after sign-in (/auth/login?returnUrl=/checkout).
 *
 * returnUrl comes from the address, and anyone can write that address (a link in an email, a message...).
 * So after sign-in we go ONLY to a path inside the app – otherwise someone could
 * "return" to someone else's site that looks like ours (open redirect).
 *
 * Allowed:     "/checkout", "/admin/orders?status=1"
 * Rejected:    "https://evil.com", "//evil.com", "/\evil.com", "javascript:...", "/auth/..."
 */
export function isSafeReturnUrl(url: string | null | undefined): url is string {
  if (!url) {
    return false;
  }
  return (
    url.startsWith('/') &&
    !url.startsWith('//') &&
    // the browser treats "\" as "/" → "/\evil.com" is the same as "//evil.com"
    !url.includes('\\') &&
    // returning to login/logout makes no sense (and could create a loop)
    !url.startsWith('/auth')
  );
}
