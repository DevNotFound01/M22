// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemData : IMessage<TItemData>
    {
        private static readonly MessageParser<TItemData> _parser = new MessageParser<TItemData>(() => new TItemData());
        
        public static MessageParser<TItemData> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemData() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        private uint special_flag_;
        public uint SpecialFlag
        {
            get { return special_flag_; }
            set { special_flag_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> sockets_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Sockets { get { return sockets_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttribute> attributes_ = new Google.Protobuf.Collections.RepeatedField<TItemAttribute>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttribute> Attributes { get { return attributes_; } }

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private uint owner_;
        public uint Owner
        {
            get { return owner_; }
            set { owner_ = value; }
        }

        private long price_;
        public long Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        private bool is_gm_owner_;
        public bool IsGmOwner
        {
            get { return is_gm_owner_; }
            set { is_gm_owner_ = value; }
        }

        private TPetAdvancedTable pet_info_;
        public TPetAdvancedTable PetInfo
        {
            get { return pet_info_; }
            set { pet_info_ = value; }
        }

        public TItemData Clone() { return new TItemData(this); }

        public TItemData(TItemData other) : this()
        {
            id_ = other.id_;
            vnum_ = other.vnum_;
            count_ = other.count_;
            special_flag_ = other.special_flag_;
            sockets_.Add(other.sockets_);
            attributes_.Add(other.attributes_);
            cell_ = other.cell_;
            owner_ = other.owner_;
            price_ = other.price_;
            is_gm_owner_ = other.is_gm_owner_;
            pet_info_ = other.pet_info_;
        }

        public override bool Equals(object other) { return Equals(other as TItemData); }
        
        public bool Equals(TItemData other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemData other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
