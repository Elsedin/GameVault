// payload as it comes from the JWT
export interface JwtPayloadDto {
  sub: string;
  email: string;
  is_admin: string;
  ver: string;
  iat: number;
  exp: number;
  aud: string;
  iss: string;
}
