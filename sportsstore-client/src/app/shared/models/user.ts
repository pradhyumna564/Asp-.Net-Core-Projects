// Shape of the API's UserDTO (returned by login, register and GET api/account).
export interface User {
  displayName: string;
  email: string;
  token: string;
}

// What we send to POST api/account/login (matches LoginDTO).
export interface LoginValues {
  email: string;
  password: string;
}

// What we send to POST api/account/register (matches RegisterDTO).
export interface RegisterValues {
  displayName: string;
  email: string;
  password: string;
}
