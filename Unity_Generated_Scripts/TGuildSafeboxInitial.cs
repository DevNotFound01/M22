// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TGuildSafeboxInitial : IMessage<TGuildSafeboxInitial>
    {
        private static readonly MessageParser<TGuildSafeboxInitial> _parser = new MessageParser<TGuildSafeboxInitial>(() => new TGuildSafeboxInitial());
        
        public static MessageParser<TGuildSafeboxInitial> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TGuildSafeboxInitial() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        private Google.Protobuf.ByteString password_;
        public Google.Protobuf.ByteString Password
        {
            get { return password_; }
            set { password_ = value; }
        }

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public TGuildSafeboxInitial Clone() { return new TGuildSafeboxInitial(this); }

        public TGuildSafeboxInitial(TGuildSafeboxInitial other) : this()
        {
            guild_id_ = other.guild_id_;
            size_ = other.size_;
            password_ = other.password_;
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as TGuildSafeboxInitial); }
        
        public bool Equals(TGuildSafeboxInitial other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TGuildSafeboxInitial other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
