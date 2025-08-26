// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TSwitchbotTable : IMessage<TSwitchbotTable>
    {
        private static readonly MessageParser<TSwitchbotTable> _parser = new MessageParser<TSwitchbotTable>(() => new TSwitchbotTable());
        
        public static MessageParser<TSwitchbotTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TSwitchbotTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        private uint inv_cell_;
        public uint InvCell
        {
            get { return inv_cell_; }
            set { inv_cell_ = value; }
        }

        private uint switcher_used_;
        public uint SwitcherUsed
        {
            get { return switcher_used_; }
            set { switcher_used_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttribute> attrs_ = new Google.Protobuf.Collections.RepeatedField<TItemAttribute>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttribute> Attrs { get { return attrs_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttribute> premium_attrs_ = new Google.Protobuf.Collections.RepeatedField<TItemAttribute>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttribute> PremiumAttrs { get { return premium_attrs_; } }

        private bool use_premium_;
        public bool UsePremium
        {
            get { return use_premium_; }
            set { use_premium_ = value; }
        }

        private bool finished_;
        public bool Finished
        {
            get { return finished_; }
            set { finished_ = value; }
        }

        public TSwitchbotTable Clone() { return new TSwitchbotTable(this); }

        public TSwitchbotTable(TSwitchbotTable other) : this()
        {
            item_id_ = other.item_id_;
            inv_cell_ = other.inv_cell_;
            switcher_used_ = other.switcher_used_;
            attrs_.Add(other.attrs_);
            premium_attrs_.Add(other.premium_attrs_);
            use_premium_ = other.use_premium_;
            finished_ = other.finished_;
        }

        public override bool Equals(object other) { return Equals(other as TSwitchbotTable); }
        
        public bool Equals(TSwitchbotTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TSwitchbotTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
