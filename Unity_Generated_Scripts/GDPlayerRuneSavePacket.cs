// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPlayerRuneSavePacket : IMessage<GDPlayerRuneSavePacket>
    {
        private static readonly MessageParser<GDPlayerRuneSavePacket> _parser = new MessageParser<GDPlayerRuneSavePacket>(() => new GDPlayerRuneSavePacket());
        
        public static MessageParser<GDPlayerRuneSavePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPlayerRuneSavePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> runes_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Runes { get { return runes_; } }

        public GDPlayerRuneSavePacket Clone() { return new GDPlayerRuneSavePacket(this); }

        public GDPlayerRuneSavePacket(GDPlayerRuneSavePacket other) : this()
        {
            player_id_ = other.player_id_;
            runes_.Add(other.runes_);
        }

        public override bool Equals(object other) { return Equals(other as GDPlayerRuneSavePacket); }
        
        public bool Equals(GDPlayerRuneSavePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPlayerRuneSavePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
