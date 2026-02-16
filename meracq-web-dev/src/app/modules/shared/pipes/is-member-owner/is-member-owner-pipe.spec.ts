import { IsMemberOwnerPipe } from './is-member-owner-pipe';

describe('IsMemberOwnerPipe', () => {
   it('create an instance', () => {
      const pipe = new IsMemberOwnerPipe();
      expect(pipe).toBeTruthy();
   });
});
