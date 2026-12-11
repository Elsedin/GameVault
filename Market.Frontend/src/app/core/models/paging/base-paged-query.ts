import {PageRequest} from './page-request';

// follows the C# class BasePagedQuery.cs
export class BasePagedQuery {
  paging: PageRequest;

  constructor() {
    this.paging = new PageRequest();
  }
}
