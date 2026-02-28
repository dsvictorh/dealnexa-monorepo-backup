import { HasAccessPipe } from './has-access-pipe';

describe('DealAccessPipe', () => {
   it('create an instance', () => {
      const pipe = new HasAccessPipe();
      expect(pipe).toBeTruthy();
   });
});
