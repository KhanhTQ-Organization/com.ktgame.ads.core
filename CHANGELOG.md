## [2.0.1](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v2.0.0...v2.0.1) (2026-12-17)


### Bug Fixes

* update setting menu ([ad61b2d](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/ad61b2dbaf453d0a535861f32bab45c9c190afd2))

# [2.0.0](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.29...v2.0.0) (2026-12-17)


### Bug Fixes

* let hosts enable app open on resume without splash ad ([1fcf862](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/1fcf86214f7729b6ab2691d686b4b7dd5494a57d))


* feat!: add AdsRuntime and merge publisher layer into core ([643a942](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/643a9423455a297e946bcd7fdbd076badf9a8526))


### Features

* move ad adapters, consent, revenue trackers and settings into core  - Move MAX/AdMob adapters, UMP/ATT consent, revenue trackers, UnityMainThreadDispatcher from services.ads - Move IAASettingSO, AdServiceSettings, RevenueAdSetting and Revenue*Data (GUIDs kept) - Add AdsSettingsAsset<T> to replace ServiceSettingsSingleton - Add OdinAttributeShims so settings compile without Odin - Move IAAFormatType, IAAMediationFlag, AnalyticsProvider enums from com.ktgame.core - Add link.xml preserving the assembly ([6f795ea](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/6f795eab40a74697f2860c249655b72e95e5740f))


### BREAKING CHANGES

* IAdPublisherExtension no longer extends IService; OnAdServiceInitializing(IArchitecture, IAdService) is replaced by OnInitializing(AdsContext). Extensions register with [assembly: AdPublisher(typeof(...))] instead of [Service].

## [1.0.29](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.28...v1.0.29) (2026-12-04)


### Bug Fixes

* update core ads ([df688e6](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/df688e68694a7957cb2f606fad2bb7dfb96cf5b7))

## [1.0.28](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.27...v1.0.28) (2026-11-05)


### Bug Fixes

* update core ([a6efee2](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/a6efee263a26cfe9ffcdcbd33e19a60e7a1e826c))

## [1.0.27](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.26...v1.0.27) (2026-08-14)


### Bug Fixes

* update coregame ([8c48c97](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/8c48c974b829aa491ff67df8dfbc51eb0cb41171))

## [1.0.26](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.25...v1.0.26) (2026-07-14)


### Bug Fixes

* update banner ([ac9e667](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/ac9e6673e6725b0154eb7a8b21750974f2e10c57))

## [1.0.25](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.24...v1.0.25) (2026-05-06)


### Bug Fixes

* re ip scope ([930f5e8](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/930f5e86d1d5077c5847966154535a50f69d0572))

## [1.0.24](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.23...v1.0.24) (2026-01-27)

## [1.0.23](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.22...v1.0.23) (2026-01-05)


### Bug Fixes

* update ads core ([8928449](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/89284497a544eb55cea55ea31823811ff8a904e4))

## [1.0.22](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.21...v1.0.22) (2025-12-15)


### Bug Fixes

* update onPaid event ([b095f0f](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/b095f0f278ae47d640738a01c68f6471bc6225af))

## [1.0.21](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.20...v1.0.21) (2025-12-15)


### Bug Fixes

* update onimpression ([a6728d3](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/a6728d3299c9ce8b0769f1343621a593f101ee75))

## [1.0.20](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.19...v1.0.20) (2025-12-11)


### Bug Fixes

* update version ([85d0546](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/85d05466238551fc92646b56a3cd45624555e6be))

## [1.0.19](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.18...v1.0.19) (2025-09-05)


### Bug Fixes

* remove auto request ads banner, mrec ([cd85010](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/cd850108bd0204edd78d6466150856f4eaadbadb))

## [1.0.18](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.17...v1.0.18) (2025-09-05)


### Bug Fixes

* ADMOD_NATIVE ([3dabd14](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/3dabd1410485937a4af388928cd16bafb15dfcdb))

## [1.0.17](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.16...v1.0.17) (2025-09-05)


### Bug Fixes

* add asmdef ([d35b3f3](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/d35b3f324dd57149c46d6a2b314695dff613e55d))

## [1.0.16](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.15...v1.0.16) (2025-08-15)


### Bug Fixes

* update ads core native, native inter , inter image ([54ab764](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/54ab764dd27745bba03b9a000f8c8da0271429e9))

## [1.0.15](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/compare/v1.0.14...v1.0.15) (2025-07-07)


### Bug Fixes

* update core ads mrec ([c6d19e4](https://github.com/KhanhTQ-Organization/com.ktgame.ads.core/commit/c6d19e4e2a639e2af36e630e0f76492dd3c1074a))

## [1.0.14](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.13...v1.0.14) (2025-07-03)


### Bug Fixes

* update workflow ([c16040b](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/c16040bb378eb50f7459d27715112040a11b7cab))

## [1.0.13](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.12...v1.0.13) (2025-07-02)


### Bug Fixes

* token ([f26081f](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/f26081fcdd9ad42e60ea222c8784e2089f5ada2c))

## [1.0.12](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.11...v1.0.12) (2025-07-02)


### Bug Fixes

* 2 ([139c827](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/139c827ee241a1d21ddc77ccc4ef5ef5505ed69b))

## [1.0.11](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.10...v1.0.11) (2025-07-02)


### Bug Fixes

* 5 ([afaaf8a](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/afaaf8a77650cfc25e336134277ed6e0647a0745))

## [1.0.10](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.9...v1.0.10) (2025-07-02)


### Bug Fixes

* 3 ([1081a59](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/1081a5975fe197ca2e484180b505b79757225112))
* 4 ([ec5a580](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/ec5a5805029c1df081e7e952844aeaef34e68b7b))

## [1.0.9](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.8...v1.0.9) (2025-07-02)


### Bug Fixes

* 2 ([8822a31](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/8822a31a2f939fef37cfc2b6c2439c0a9958cf49))

## [1.0.8](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.7...v1.0.8) (2025-07-02)


### Bug Fixes

* 1 ([d8a03c6](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/d8a03c6becd2f61c9e02cfd4307b640923ab2b0b))
* 1 ([c87a5f1](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/c87a5f1fda884588e16e56c78e25d3214f758bba))
* check ([16b25ce](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/16b25cea8883e1f89646b16eae3f4593ac263d57))
* fix ([a926998](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/a926998893915dea51ecb641414029c54ff23b5b))
* remove if ([9d5a0e0](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/9d5a0e06d351328fe856e82bd8fe9bcb5a3784d5))
* test ([33cdfd2](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/33cdfd27a654048163e531c9c99ae78738e60833))
* trigger ([ae11354](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/ae11354754a0e60c8b21f0aaa5891758d3b3860c))

## [1.0.7](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.6...v1.0.7) (2025-07-02)


### Bug Fixes

* add if ([2dbd215](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/2dbd215e2214b6235a041295123c456f03dd58ad))
* ci ([ba2666c](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/ba2666c53f6a1cae4052b0843bd56a520548a5db))

## [1.0.6](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.5...v1.0.6) (2025-07-02)


### Bug Fixes

* ci ([59b9315](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/59b93152d048e80c349a31c64612a191c6ff1803))

## [1.0.5](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.4...v1.0.5) (2025-07-02)


### Bug Fixes

* cicd ([0deb64a](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/0deb64afcd75e897aed977b98f382702e4112020))
* fix ([f759a1b](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/f759a1bfcc35e8c85b83bdd8c96222d78625ef53))
* fix ([bd626cd](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/bd626cdc4d65a14a418a5bbd2720e247f3075428))
* release package version ([36197e9](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/36197e922a92c5504625f21cf0cd698437e6e84c))

## [1.0.4](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.3...v1.0.4) (2025-07-02)


### Bug Fixes

* add verdaccio ([1221bf5](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/1221bf55bf035c4afe521bb6acaa8d29b03b77fb))

## [1.0.3](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.2...v1.0.3) (2025-07-01)


### Bug Fixes

* mrec ([3422610](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/342261085ce2afead0132f6c2a8b8af3e9e5847f))

## [1.0.2](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/compare/v1.0.1...v1.0.2) (2025-04-17)


### Bug Fixes

* add extemsions ([d4a89a1](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/d4a89a1e1aee6768ae4a4d451400da35fe7a491b))
* release ([494c433](https://github.com/KhanhTQ-hub/com.ktgame.ads.core/commit/494c43348cf0e9bb099bb9d8b0691c9718e840b5))
