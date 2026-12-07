/**
 * Maximum lengths of user fields — the same as MarketUserEntity.Constraints on the backend.
 * Used by registration (auth/register) and the profile (account/my-profile).
 * The password rule is in core/forms/validators.ts (AppValidators.password).
 */
export const USER_CONSTRAINTS = {
  firstnameMaxLength: 100,
  lastnameMaxLength: 100,
  emailMaxLength: 200,
  addressMaxLength: 200,
  cityMaxLength: 100
} as const;
