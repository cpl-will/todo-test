import { expect, test } from 'vitest';

import { add } from './todo';

test('does not throw', () => {
    expect(add).not.toThrow();
});
