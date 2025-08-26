// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDQuestSavePacket : IMessage<GDQuestSavePacket>
    {
        private static readonly MessageParser<GDQuestSavePacket> _parser = new MessageParser<GDQuestSavePacket>(() => new GDQuestSavePacket());
        
        public static MessageParser<GDQuestSavePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDQuestSavePacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TQuestTable> datas_ = new Google.Protobuf.Collections.RepeatedField<TQuestTable>();
        public Google.Protobuf.Collections.RepeatedField<TQuestTable> Datas { get { return datas_; } }

        public GDQuestSavePacket Clone() { return new GDQuestSavePacket(this); }

        public GDQuestSavePacket(GDQuestSavePacket other) : this()
        {
            datas_.Add(other.datas_);
        }

        public override bool Equals(object other) { return Equals(other as GDQuestSavePacket); }
        
        public bool Equals(GDQuestSavePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDQuestSavePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
