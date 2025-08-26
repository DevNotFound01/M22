// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGOnQuestTriggerPacket : IMessage<CGOnQuestTriggerPacket>
    {
        private static readonly MessageParser<CGOnQuestTriggerPacket> _parser = new MessageParser<CGOnQuestTriggerPacket>(() => new CGOnQuestTriggerPacket());
        
        public static MessageParser<CGOnQuestTriggerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGOnQuestTriggerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private int arg_;
        public int Arg
        {
            get { return arg_; }
            set { arg_ = value; }
        }

        public CGOnQuestTriggerPacket Clone() { return new CGOnQuestTriggerPacket(this); }

        public CGOnQuestTriggerPacket(CGOnQuestTriggerPacket other) : this()
        {
            index_ = other.index_;
            arg_ = other.arg_;
        }

        public override bool Equals(object other) { return Equals(other as CGOnQuestTriggerPacket); }
        
        public bool Equals(CGOnQuestTriggerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGOnQuestTriggerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
