Copy the C# files into Assets in a disposable Unity project, preserving the Editor folder. Install EditorIcons and run Unity with `-batchmode -quit -executeMethod ResolverProbe.Run`. The probe assigns icons to its own script and deletes its temporary textures after the test.

The same run checks browser filtering and theme previews. Expect two intentional warnings from BrokenPack and the first dark preview of BrowserProbe/retry. The probe verifies that the faulty pack publishes nothing, repeated requests are throttled, the light preview works, and invalidation enables a retry.
