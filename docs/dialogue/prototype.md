# Prototype dialogue (T-12)

Status: ready for David to review. 22 December 2026.

The tone is natural and calm, with only light humour. The lines fit one simple room in a kampung, served by its owner. The game can pick any "now" version of a line. Lines marked "later" need the bigger, modern hotel, so skip them for now. The game fills in `{price}`. In `bargain_discount` it is the new, lower price.

## Guest arrives: `guest_greeting`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| guest_greeting_01 | Guest | Permisi, Kak. Masih ada kamar kosong? | Excuse me. Are there any rooms free? | now |
| guest_greeting_02 | Guest | Halo, saya mau nginap. Masih ada kamar? | Hi, I'd like to stay the night. Any rooms left? | now |
| guest_greeting_03 | Guest | Permisi, hotelnya sudah buka, kan? | Excuse me, the hotel is open, right? | later |
| guest_greeting_04 | Guest | Kata Bu Sri, di sini ada kamar. Masih kosong, Kak? | Bu Sri says there's a room here. Is it still free? | now |

## Owner welcomes them: `reception_greeting`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| reception_greeting_01 | Owner | Selamat datang di Hotel Juragan! | Welcome to Hotel Juragan! | later |
| reception_greeting_02 | Owner | Selamat datang, Kak. Ada yang bisa dibantu? | Welcome. How can I help? | now |
| reception_greeting_03 | Owner | Selamat datang! Maaf, sebagian masih dibangun. | Welcome! Sorry, part of it is still being built. | later |
| reception_greeting_04 | Owner | Selamat datang, Kak. Silakan duduk dulu. | Welcome. Please have a seat. | now |
| reception_greeting_05 | Owner | Selamat datang! Mau nginap, Kak? | Welcome! Would you like to stay the night? | now |

## Guest asks for one night: `guest_booking`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| guest_booking_01 | Guest | Satu kamar buat semalam, ya, Kak. | One room for one night, please. | now |
| guest_booking_02 | Guest | Saya mau pesan satu kamar, semalam saja. | I'd like to book one room, just for one night. | now |
| guest_booking_03 | Guest | Semalam saja, Kak. Besok pagi saya jalan lagi. | Just one night. I'm back on the road tomorrow morning. | now |

## Owner says the price: `reception_price`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| reception_price_01 | Owner | Semalam {price}, Kak. | It's {price} a night. | now |
| reception_price_02 | Owner | Harganya {price} per malam, Kak. | The price is {price} per night. | now |
| reception_price_03 | Owner | {price} semalam, Kak. Kamarnya masih baru. | {price} a night. The room is still new. | now |

## Owner gives the room: `reception_accept`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| reception_accept_01 | Owner | Baik, Kak. Ini kuncinya, selamat istirahat. | All right. Here's your key, have a good rest. | now |
| reception_accept_02 | Owner | Kamarnya sudah siap. Silakan, ini kuncinya. | Your room is ready. Here's the key. | now |
| reception_accept_03 | Owner | Ini kuncinya. Kamarnya baru satu, jadi gampang dicari. | Here's the key. There's only one room so far, so it's easy to find. | later |
| reception_accept_04 | Owner | Ini kuncinya, Kak. Kamarnya yang di depan itu. | Here's the key. It's the room just over there. | now |

## Guest takes the room: `guest_accept`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| guest_accept_01 | Guest | Oke, saya ambil. Makasih, Kak. | Okay, I'll take it. Thanks. | now |
| guest_accept_02 | Guest | Boleh, saya ambil kamarnya. Ini uangnya. | Sure, I'll take the room. Here's the money. | now |
| guest_accept_03 | Guest | Wah, lebih murah dari yang saya kira. Saya ambil, ya. | Oh, cheaper than I expected. I'll take it. | now |

## No room, or the player refuses: `reception_reject`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| reception_reject_01 | Owner | Maaf, Kak, hari ini kami belum bisa terima tamu. | Sorry, we can't take guests today. | now |
| reception_reject_02 | Owner | Mohon maaf, Kak, belum ada kamar yang siap. | I'm sorry, no room is ready yet. | now |
| reception_reject_03 | Owner | Maaf, ya, Kak. Kamar lainnya masih dibangun. | Sorry. The other rooms are still being built. | later |
| reception_reject_04 | Owner | Maaf, Kak, kamarnya masih dibersihkan. | Sorry, the room is still being cleaned. | now |

## Guest leaves without a room: `guest_reject`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| guest_reject_01 | Guest | Oh, ya sudah. Makasih, Kak. | Oh, all right then. Thanks. | now |
| guest_reject_02 | Guest | Nggak apa-apa, Kak. Saya cari tempat lain dulu. | No problem. I'll look for somewhere else. | now |
| guest_reject_03 | Guest | Yah, sayang banget. Lain kali saya coba lagi, deh. | Aw, that's a shame. I'll try again another time. | now |

## Guest checks out: `guest_checkout`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| guest_checkout_01 | Guest | Saya pamit, ya, Kak. Ini kuncinya. | I'm heading off. Here's the key. | now |
| guest_checkout_02 | Guest | Makasih, Kak. Saya mau lanjut jalan. | Thanks. I'm continuing my trip. | now |
| guest_checkout_03 | Guest | Mau check-out, Kak. Hampir saja kuncinya kebawa. | Checking out. I almost took the key with me. | now |

## Good review: `review_good`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| review_good_01 | Guest | Kamarnya bersih, kasurnya empuk. Harganya juga pas di kantong. | Clean room, soft bed. The price suits my budget too. | now |
| review_good_02 | Guest | Gedungnya mewah, tapi harganya masih masuk akal. Bakal balik lagi. | Fancy building, but the price is still reasonable. I'll be back. | later |
| review_good_03 | Guest | Tidurnya nyenyak, stafnya ramah. Semoga cepat selesai dibangun. | Slept well, friendly staff. Hope they finish building it soon. | later |
| review_good_04 | Guest | Kamarnya sederhana, tapi bersih dan nyaman. Harganya pas. | Simple room, but clean and comfortable. Fair price. | now |
| review_good_05 | Guest | Tidurnya nyenyak, pemiliknya ramah. Kapan-kapan saya balik lagi. | Slept well, friendly owner. I'll come back sometime. | now |

## Bad review: `review_bad`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| review_bad_01 | Guest | Lobinya bagus, sayang kamarnya nggak sebagus itu. | Nice lobby. Shame the room isn't as nice. | later |
| review_bad_02 | Guest | Kamarnya belum dibersihkan waktu saya datang. Agak kecewa. | The room hadn't been cleaned when I arrived. A bit disappointed. | now |
| review_bad_03 | Guest | Harganya oke, tapi kebersihannya perlu diperhatikan lagi. | The price is okay, but the cleaning needs more attention. | now |
| review_bad_04 | Guest | Kamarnya agak panas, jadi saya susah tidur. | The room was a bit hot, so I had trouble sleeping. | now |

## Pak RT offers the plot: `rt_intro`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| rt_intro_01 | Pak RT | Katanya Kakak mau buka penginapan, ya? | I hear you want to open a guesthouse? | now |
| rt_intro_02 | Pak RT | Tanah di sebelah warung Bu Sri itu lagi dijual, Kak. | The plot beside Bu Sri's warung is for sale. | now |
| rt_intro_a | Player | Harganya berapa, Pak? | How much is it? | now |
| rt_intro_b | Player | Boleh dicicil nggak, Pak? | Can I pay in instalments? | now |
| rt_intro_c | Player | Tanahnya aman kan, Pak? | The land is safe to buy, right? | now |
| rt_intro_a_reply | Pak RT | Ada uang mukanya, Kak. Sisanya bisa dicicil. | There's a down payment. The rest can be paid in instalments. | now |
| rt_intro_b_reply | Pak RT | Boleh. Bayar uang muka dulu, sisanya dicicil. | Yes. Pay the down payment first, then the rest in instalments. | now |
| rt_intro_c_reply | Pak RT | Aman, Kak. Suratnya lengkap, tetangganya juga baik. | Yes. The papers are complete, and the neighbours are nice too. | now |
| rt_intro_end | Pak RT | Coba dilihat dulu rinciannya, Kak. | Have a look at the details first. | now |

## The first guest asks a question: `guest_question`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| guest_question_01 | Guest | Kamarnya ada kipasnya, Kak? | Does the room have a fan? | now |
| guest_question_a | Owner | Ada, Kak. Kipasnya di dalam kamar. | Yes. It's inside the room. | now |
| guest_question_b | Owner | Ada. Kalau malam di sini juga adem. | Yes. It's also cool here at night. | now |
| guest_question_c | Owner | Ada, Kak. Jendelanya juga bisa dibuka. | Yes. You can open the window too. | now |

## A guest asks for a lower price: `guest_bargain`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| guest_bargain_01 | Guest | Boleh kurang sedikit nggak, Kak? | Could you lower it a little? | now |
| guest_bargain_02 | Guest | Saya cuma numpang tidur. Bisa lebih murah, Kak? | I only need a place to sleep. Can it be cheaper? | now |
| guest_bargain_03 | Guest | {price}, ya? Uang saya agak mepet. Bisa kurang? | {price}? My money is a bit tight. Can it be less? | now |

## The owner gives a discount: `bargain_discount`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| bargain_discount_01 | Owner | Boleh, Kak. Jadi {price}, ya. | Sure. Then it's {price}. | now |
| bargain_discount_02 | Owner | Ya sudah, buat Kakak {price} saja. | All right, just {price} for you. | now |
| bargain_discount_03 | Owner | Bisa. {price}, tapi check-out tepat waktu, ya. | Okay. {price}, but please check out on time. | now |

## The owner keeps the price: `bargain_keep`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| bargain_keep_01 | Owner | Maaf, Kak, harganya sudah pas. | Sorry, the price is already fair. | now |
| bargain_keep_02 | Owner | Belum bisa, Kak. {price} itu sudah termasuk kipas. | I can't. {price} already includes a fan. | now |
| bargain_keep_03 | Owner | Maaf, ya, Kak. Harganya memang segitu. | Sorry, that's the price. | now |

## The owner jokes: `bargain_joke`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| bargain_joke_01 | Owner | Kalau kurang lagi, nanti saya yang numpang tidur, Kak. | Any lower and I'll be the one needing a place to sleep. | now |
| bargain_joke_02 | Owner | Boleh kurang, tapi bantalnya saya ambil satu, ya. | It can be less, but I'm taking one of the pillows. | now |
| bargain_joke_03 | Owner | Wah, jago nawar. Sering ke pasar, ya, Kak? | Wow, you're good at this. Do you go to the market a lot? | now |

## The guest accepts: `bargain_stay`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| bargain_stay_01 | Guest | Ya sudah, saya ambil. Makasih, Kak. | All right, I'll take it. Thanks. | now |
| bargain_stay_02 | Guest | Oke, nggak apa-apa. Saya jadi nginap. | Okay, that's fine. I'll stay. | now |
| bargain_stay_03 | Guest | Boleh, deh. Saya sudah capek di jalan. | Fine then. I'm tired from the trip. | now |

## The guest goes elsewhere: `bargain_leave`
| ID | Speaker | Text | Meaning in English | When |
|---|---|---|---|---|
| bargain_leave_01 | Guest | Kalau begitu, saya cari yang lain dulu, Kak. | In that case, I'll look elsewhere first. | now |
| bargain_leave_02 | Guest | Belum cocok, Kak. Makasih, ya. | It's not quite right for me. Thanks. | now |
| bargain_leave_03 | Guest | Saya tanya Mas Budi dulu, ya, Kak. Permisi. | I'll ask Mas Budi first. Excuse me. | now |
