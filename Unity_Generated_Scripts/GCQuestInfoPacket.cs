// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCQuestInfoPacket : IMessage<GCQuestInfoPacket>
    {
        private static readonly MessageParser<GCQuestInfoPacket> _parser = new MessageParser<GCQuestInfoPacket>(() => new GCQuestInfoPacket());
        
        public static MessageParser<GCQuestInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCQuestInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private uint flag_;
        public uint Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        private bool is_begin_;
        public bool IsBegin
        {
            get { return is_begin_; }
            set { is_begin_ = value; }
        }

        private Google.Protobuf.ByteString title_;
        public Google.Protobuf.ByteString Title
        {
            get { return title_; }
            set { title_ = value; }
        }

        private uint cat_id_;
        public uint CatId
        {
            get { return cat_id_; }
            set { cat_id_ = value; }
        }

        private Google.Protobuf.ByteString clock_name_;
        public Google.Protobuf.ByteString ClockName
        {
            get { return clock_name_; }
            set { clock_name_ = value; }
        }

        private int clock_value_;
        public int ClockValue
        {
            get { return clock_value_; }
            set { clock_value_ = value; }
        }

        private Google.Protobuf.ByteString counter_name_;
        public Google.Protobuf.ByteString CounterName
        {
            get { return counter_name_; }
            set { counter_name_ = value; }
        }

        private int counter_value_;
        public int CounterValue
        {
            get { return counter_value_; }
            set { counter_value_ = value; }
        }

        private Google.Protobuf.ByteString icon_file_name_;
        public Google.Protobuf.ByteString IconFileName
        {
            get { return icon_file_name_; }
            set { icon_file_name_ = value; }
        }

        public GCQuestInfoPacket Clone() { return new GCQuestInfoPacket(this); }

        public GCQuestInfoPacket(GCQuestInfoPacket other) : this()
        {
            index_ = other.index_;
            flag_ = other.flag_;
            is_begin_ = other.is_begin_;
            title_ = other.title_;
            cat_id_ = other.cat_id_;
            clock_name_ = other.clock_name_;
            clock_value_ = other.clock_value_;
            counter_name_ = other.counter_name_;
            counter_value_ = other.counter_value_;
            icon_file_name_ = other.icon_file_name_;
        }

        public override bool Equals(object other) { return Equals(other as GCQuestInfoPacket); }
        
        public bool Equals(GCQuestInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCQuestInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
