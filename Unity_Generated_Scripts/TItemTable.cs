// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemTable : IMessage<TItemTable>
    {
        private static readonly MessageParser<TItemTable> _parser = new MessageParser<TItemTable>(() => new TItemTable());
        
        public static MessageParser<TItemTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint vnum_range_;
        public uint VnumRange
        {
            get { return vnum_range_; }
            set { vnum_range_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint sub_type_;
        public uint SubType
        {
            get { return sub_type_; }
            set { sub_type_ = value; }
        }

        private uint weight_;
        public uint Weight
        {
            get { return weight_; }
            set { weight_ = value; }
        }

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        private uint anti_flags_;
        public uint AntiFlags
        {
            get { return anti_flags_; }
            set { anti_flags_ = value; }
        }

        private uint flags_;
        public uint Flags
        {
            get { return flags_; }
            set { flags_ = value; }
        }

        private uint wear_flags_;
        public uint WearFlags
        {
            get { return wear_flags_; }
            set { wear_flags_ = value; }
        }

        private uint immune_flags_;
        public uint ImmuneFlags
        {
            get { return immune_flags_; }
            set { immune_flags_ = value; }
        }

        private long gold_;
        public long Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private long shop_buy_price_;
        public long ShopBuyPrice
        {
            get { return shop_buy_price_; }
            set { shop_buy_price_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemLimit> limits_ = new Google.Protobuf.Collections.RepeatedField<TItemLimit>();
        public Google.Protobuf.Collections.RepeatedField<TItemLimit> Limits { get { return limits_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemApply> applies_ = new Google.Protobuf.Collections.RepeatedField<TItemApply>();
        public Google.Protobuf.Collections.RepeatedField<TItemApply> Applies { get { return applies_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<int> values_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Values { get { return values_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<int> sockets_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Sockets { get { return sockets_; } }

        private uint refined_vnum_;
        public uint RefinedVnum
        {
            get { return refined_vnum_; }
            set { refined_vnum_ = value; }
        }

        private uint refine_set_;
        public uint RefineSet
        {
            get { return refine_set_; }
            set { refine_set_ = value; }
        }

        private uint alter_to_magic_item_pct_;
        public uint AlterToMagicItemPct
        {
            get { return alter_to_magic_item_pct_; }
            set { alter_to_magic_item_pct_ = value; }
        }

        private uint specular_;
        public uint Specular
        {
            get { return specular_; }
            set { specular_ = value; }
        }

        private uint gain_socket_pct_;
        public uint GainSocketPct
        {
            get { return gain_socket_pct_; }
            set { gain_socket_pct_ = value; }
        }

        private int addon_type_;
        public int AddonType
        {
            get { return addon_type_; }
            set { addon_type_ = value; }
        }

        private int limit_real_time_first_use_index_;
        public int LimitRealTimeFirstUseIndex
        {
            get { return limit_real_time_first_use_index_; }
            set { limit_real_time_first_use_index_ = value; }
        }

        private int limit_timer_based_on_wear_index_;
        public int LimitTimerBasedOnWearIndex
        {
            get { return limit_timer_based_on_wear_index_; }
            set { limit_timer_based_on_wear_index_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString> locale_name_ = new Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString>();
        public Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString> LocaleName { get { return locale_name_; } }

        public TItemTable Clone() { return new TItemTable(this); }

        public TItemTable(TItemTable other) : this()
        {
            vnum_ = other.vnum_;
            vnum_range_ = other.vnum_range_;
            name_ = other.name_;
            type_ = other.type_;
            sub_type_ = other.sub_type_;
            weight_ = other.weight_;
            size_ = other.size_;
            anti_flags_ = other.anti_flags_;
            flags_ = other.flags_;
            wear_flags_ = other.wear_flags_;
            immune_flags_ = other.immune_flags_;
            gold_ = other.gold_;
            shop_buy_price_ = other.shop_buy_price_;
            limits_.Add(other.limits_);
            applies_.Add(other.applies_);
            values_.Add(other.values_);
            sockets_.Add(other.sockets_);
            refined_vnum_ = other.refined_vnum_;
            refine_set_ = other.refine_set_;
            alter_to_magic_item_pct_ = other.alter_to_magic_item_pct_;
            specular_ = other.specular_;
            gain_socket_pct_ = other.gain_socket_pct_;
            addon_type_ = other.addon_type_;
            limit_real_time_first_use_index_ = other.limit_real_time_first_use_index_;
            limit_timer_based_on_wear_index_ = other.limit_timer_based_on_wear_index_;
            locale_name_.Add(other.locale_name_);
        }

        public override bool Equals(object other) { return Equals(other as TItemTable); }
        
        public bool Equals(TItemTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
