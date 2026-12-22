# Prototype dialogue (T-12)

Status: ready for David to review. 22 December 2026.

The tone is natural and calm, with only light humour. The lines suit a modern hotel that is half finished, with one room ready. Each situation has three versions, and the game can pick any of them. It fills in `{price}`.

## Guest arrives: `guest_greeting`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| guest_greeting_01 | Guest | Permisi, Kak. Masih ada kamar kosong? | Excuse me. Are there any rooms free? |
| guest_greeting_02 | Guest | Halo, saya mau nginap. Masih ada kamar? | Hi, I'd like to stay the night. Any rooms left? |
| guest_greeting_03 | Guest | Permisi, hotelnya sudah buka, kan? | Excuse me, the hotel is open, right? |

## Receptionist welcomes them: `reception_greeting`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| reception_greeting_01 | Receptionist | Selamat datang di Hotel Juragan! | Welcome to Hotel Juragan! |
| reception_greeting_02 | Receptionist | Selamat datang, Kak. Ada yang bisa dibantu? | Welcome. How can I help? |
| reception_greeting_03 | Receptionist | Selamat datang! Maaf, sebagian masih dibangun. | Welcome! Sorry, part of it is still being built. |

## Guest asks for one night: `guest_booking`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| guest_booking_01 | Guest | Satu kamar buat semalam, ya, Kak. | One room for one night, please. |
| guest_booking_02 | Guest | Saya mau pesan satu kamar, semalam saja. | I'd like to book one room, just for one night. |
| guest_booking_03 | Guest | Semalam saja, Kak. Besok pagi saya jalan lagi. | Just one night. I'm back on the road tomorrow morning. |

## Receptionist says the price: `reception_price`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| reception_price_01 | Receptionist | Semalam {price}, Kak. | It's {price} a night. |
| reception_price_02 | Receptionist | Harganya {price} per malam, Kak. | The price is {price} per night. |
| reception_price_03 | Receptionist | {price} semalam, Kak. Kamarnya masih baru. | {price} a night. The room is still new. |

## Receptionist gives the room: `reception_accept`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| reception_accept_01 | Receptionist | Baik, Kak. Ini kuncinya, selamat istirahat. | All right. Here's your key, have a good rest. |
| reception_accept_02 | Receptionist | Kamarnya sudah siap. Silakan, ini kuncinya. | Your room is ready. Here's the key. |
| reception_accept_03 | Receptionist | Ini kuncinya. Kamarnya baru satu, jadi gampang dicari. | Here's the key. There's only one room so far, so it's easy to find. |

## Guest takes the room: `guest_accept`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| guest_accept_01 | Guest | Oke, saya ambil. Makasih, Kak. | Okay, I'll take it. Thanks. |
| guest_accept_02 | Guest | Boleh, saya ambil kamarnya. Ini uangnya. | Sure, I'll take the room. Here's the money. |
| guest_accept_03 | Guest | Wah, lebih murah dari yang saya kira. Saya ambil, ya. | Oh, cheaper than I expected. I'll take it. |

## No room, or the player refuses: `reception_reject`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| reception_reject_01 | Receptionist | Maaf, Kak, hari ini kami belum bisa terima tamu. | Sorry, we can't take guests today. |
| reception_reject_02 | Receptionist | Mohon maaf, Kak, belum ada kamar yang siap. | I'm sorry, no room is ready yet. |
| reception_reject_03 | Receptionist | Maaf, ya, Kak. Kamar lainnya masih dibangun. | Sorry. The other rooms are still being built. |

## Guest leaves without a room: `guest_reject`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| guest_reject_01 | Guest | Oh, ya sudah. Makasih, Kak. | Oh, all right then. Thanks. |
| guest_reject_02 | Guest | Nggak apa-apa, Kak. Saya cari tempat lain dulu. | No problem. I'll look for somewhere else. |
| guest_reject_03 | Guest | Yah, sayang banget. Lain kali saya coba lagi, deh. | Aw, that's a shame. I'll try again another time. |

## Guest checks out: `guest_checkout`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| guest_checkout_01 | Guest | Saya pamit, ya, Kak. Ini kuncinya. | I'm heading off. Here's the key. |
| guest_checkout_02 | Guest | Makasih, Kak. Saya mau lanjut jalan. | Thanks. I'm continuing my trip. |
| guest_checkout_03 | Guest | Mau check-out, Kak. Hampir saja kuncinya kebawa. | Checking out. I almost took the key with me. |

## Good review: `review_good`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| review_good_01 | Guest | Kamarnya bersih, kasurnya empuk. Harganya juga pas di kantong. | Clean room, soft bed. The price suits my budget too. |
| review_good_02 | Guest | Gedungnya mewah, tapi harganya masih masuk akal. Bakal balik lagi. | Fancy building, but the price is still reasonable. I'll be back. |
| review_good_03 | Guest | Tidurnya nyenyak, stafnya ramah. Semoga cepat selesai dibangun. | Slept well, friendly staff. Hope they finish building it soon. |

## Bad review: `review_bad`
| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| review_bad_01 | Guest | Lobinya bagus, sayang kamarnya nggak sebagus itu. | Nice lobby. Shame the room isn't as nice. |
| review_bad_02 | Guest | Kamarnya belum dibersihkan waktu saya datang. Agak kecewa. | The room hadn't been cleaned when I arrived. A bit disappointed. |
| review_bad_03 | Guest | Harganya oke, tapi kebersihannya perlu diperhatikan lagi. | The price is okay, but the cleaning needs more attention. |
